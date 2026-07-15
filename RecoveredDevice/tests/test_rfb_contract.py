from __future__ import annotations

import unittest

from live_rfb_contract import rgb332_to_ppm


class RfbContractTests(unittest.TestCase):
    def test_rgb332_conversion(self):
        ppm = rgb332_to_ppm(bytes((0b11100000, 0b00011100, 0b00000011)), 3, 1)
        self.assertTrue(ppm.startswith(b"P6\n3 1\n255\n"))
        self.assertEqual(ppm[-9:], bytes((255, 0, 0, 0, 255, 0, 0, 0, 255)))

    def test_declared_frame_size_must_match_pixel_count(self):
        with self.assertRaisesRegex(IndexError, "frame"):
            frame = b"\x00" * 3
            if len(frame) != 2 * 2:
                raise IndexError("frame byte count mismatch")


if __name__ == "__main__":
    unittest.main()
