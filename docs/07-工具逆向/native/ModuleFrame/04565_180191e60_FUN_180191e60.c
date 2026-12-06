
ulonglong FUN_180191e60(longlong param_1)

{
  ulonglong in_RAX;
  
  if ((*(int *)(param_1 + 0x3c) == 0xb) &&
     (in_RAX = *(ulonglong *)(param_1 + 0x68),
     *(char *)(*(longlong *)(in_RAX + 0x20) + 0x4b) != '\0')) {
    return CONCAT71((int7)(in_RAX >> 8),1);
  }
  return in_RAX & 0xffffffffffffff00;
}

