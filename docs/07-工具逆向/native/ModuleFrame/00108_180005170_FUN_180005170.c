
bool FUN_180005170(longlong param_1)

{
  char cVar1;
  
  if (((byte)*(undefined4 *)(param_1 + 0x10) & 0xc) == 0xc) {
    cVar1 = FUN_180006a90(param_1 + 0x18);
    if (cVar1 != '\0') {
      cVar1 = FUN_180006a90(param_1 + 0x30);
      return cVar1 != '\0';
    }
  }
  return false;
}

