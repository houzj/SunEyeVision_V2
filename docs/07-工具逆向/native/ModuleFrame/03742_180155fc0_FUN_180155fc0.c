
void FUN_180155fc0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  uint uVar3;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  if (*(longlong *)(param_1 + 8) == 0) {
    FUN_180157300(*(undefined8 *)(param_2 + 0x20),param_4,(longlong *)(param_1 + 8),param_4,
                  0xfffffffffffffffe);
  }
  else {
    uVar2 = *(ulonglong *)(param_2 + 0x20) | 1;
    lVar1 = 0x3f;
    if (uVar2 != 0) {
      for (; uVar2 >> lVar1 == 0; lVar1 = lVar1 + -1) {
      }
    }
    uVar3 = (uint)(((int)lVar1 + 1) * 0x4d1) >> 0xc;
    FUN_180158cf0(local_30,(uVar3 - (*(ulonglong *)(param_2 + 0x20) <
                                    *(ulonglong *)(&DAT_18021ce40 + (ulonglong)uVar3 * 8))) + 1);
    FUN_180157300(*(undefined8 *)(param_2 + 0x20),param_4);
    if ((local_20 != 0) && (local_18 != 0)) {
      FUN_180159fb0(local_28,local_18,local_18 + local_20);
    }
  }
  return;
}

