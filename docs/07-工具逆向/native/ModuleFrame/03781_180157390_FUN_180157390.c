
void FUN_180157390(ulonglong param_1,uint param_2,undefined8 param_3)

{
  longlong lVar1;
  uint uVar2;
  
  lVar1 = 0x3f;
  if ((param_1 | 1) != 0) {
    for (; (param_1 | 1) >> lVar1 == 0; lVar1 = lVar1 + -1) {
    }
  }
  uVar2 = (uint)(((int)lVar1 + 1) * 0x4d1) >> 0xc;
  uVar2 = (uVar2 - (param_1 < *(ulonglong *)(&DAT_18021ce40 + (ulonglong)uVar2 * 8))) + 1;
  if (uVar2 < param_2) {
    FUN_180159fb0(param_3,"0000000000000000000",
                  "0000000000000000000" + ((ulonglong)param_2 - (ulonglong)uVar2));
  }
  FUN_180157300(param_1,param_3);
  return;
}

