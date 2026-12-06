
void FUN_180157020(uint param_1,undefined8 param_2)

{
  int iVar1;
  uint uVar2;
  
  iVar1 = 0x1f;
  if ((param_1 | 1) != 0) {
    for (; (param_1 | 1) >> iVar1 == 0; iVar1 = iVar1 + -1) {
    }
  }
  uVar2 = (uint)((iVar1 + 1) * 0x4d1) >> 0xc;
  uVar2 = (uVar2 - (param_1 < *(uint *)(&DAT_18021cd88 + (ulonglong)uVar2 * 4))) + 1;
  if (uVar2 < 3) {
    FUN_180159fb0(param_2,"0000000000000000000","0000000000000000000" + (3 - (ulonglong)uVar2));
  }
  FUN_180158480(param_1,param_2);
  return;
}

