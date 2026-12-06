
void FUN_180151e70(longlong param_1,longlong param_2)

{
  if (param_2 != 0) {
    param_1 = param_1 + 0x38;
    do {
      if (param_1 != 0x38) {
        *(undefined8 *)(param_1 + -0x30) = 0;
        *(undefined8 *)(param_1 + -0x10) = 0;
        *(undefined ***)(param_1 + -0x20) =
             fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
        *(longlong *)(param_1 + -0x18) = param_1;
        *(undefined8 *)(param_1 + -8) = 0xb0;
        *(undefined8 *)(param_1 + 0xb0) = 0;
        *(undefined4 *)(param_1 + 0xb8) = 0;
        *(undefined8 *)(param_1 + 0xc0) = 0;
        *(undefined8 *)(param_1 + 200) = 0;
        *(undefined8 *)(param_1 + 0xd0) = 0;
      }
      param_1 = param_1 + 0x110;
      param_2 = param_2 + -1;
    } while (param_2 != 0);
  }
  return;
}

