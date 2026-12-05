
int FUN_180011fe0(void)

{
  uint uVar1;
  
  uVar1 = func_0x00018000dd54();
  return ((int)(uVar1 + ((int)uVar1 >> 0x1f & 7U)) >> 3) + (uint)((uVar1 & 7) != 0);
}

