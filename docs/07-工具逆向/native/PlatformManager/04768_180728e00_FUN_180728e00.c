
void FUN_180728e00(uint param_1,undefined8 param_2)

{
  uint uVar1;
  int iVar2;
  undefined1 auStackX_c [4];
  
  if (param_1 < 0x80) {
    iVar2 = 1;
  }
  else {
    if (param_1 < 0x800) {
      iVar2 = 2;
      uVar1 = param_1 & 0x7c0 | 0x3020;
    }
    else {
      if (param_1 < 0x10000) {
        iVar2 = 3;
        uVar1 = param_1 & 0xf000 | 0xe0808;
      }
      else {
        if (0x1fffff < param_1) {
          FUN_18072b570(param_2,&UNK_180771078);
          return;
        }
        iVar2 = 4;
        uVar1 = (param_1 & 0x1c0000 | 0xffc20202) << 2 | param_1 & 0x3f000;
      }
      uVar1 = uVar1 << 2 | param_1 & 0xfc0;
    }
    param_1 = uVar1 << 2 | param_1 & 0x3f;
  }
  func_0x0001806e60c0(param_1);
  FUN_180581e20(param_2,auStackX_c + -(longlong)iVar2);
  return;
}

