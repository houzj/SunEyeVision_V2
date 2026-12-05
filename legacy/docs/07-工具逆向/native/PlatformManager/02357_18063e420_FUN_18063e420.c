
void FUN_18063e420(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  uint uVar3;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  if (*(longlong *)(param_1 + 8) == 0) {
    FUN_180646b20(*(undefined8 *)(param_2 + 0x20),param_4,(longlong *)(param_1 + 8),param_4,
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
    FUN_18063d0a0(auStack_30,
                  (uVar3 - (*(ulonglong *)(param_2 + 0x20) <
                           *(ulonglong *)(&UNK_1807c8f30 + (ulonglong)uVar3 * 8))) + 1);
    FUN_180646b20(*(undefined8 *)(param_2 + 0x20),param_4);
    if ((lStack_20 != 0) && (lStack_18 != 0)) {
      FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
    }
  }
  return;
}

