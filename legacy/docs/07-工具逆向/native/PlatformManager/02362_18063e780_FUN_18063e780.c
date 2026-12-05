
void FUN_18063e780(longlong param_1,longlong param_2,undefined8 param_3,undefined8 *param_4)

{
  uint uVar1;
  char *pcVar2;
  int iVar3;
  uint uVar4;
  longlong lVar5;
  longlong lVar6;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  uVar1 = *(uint *)(param_2 + 0x40);
  if (uVar1 != 0) {
    if (*(longlong *)(param_1 + 8) == 0) {
      pcVar2 = *(char **)(param_2 + 0x38);
      if (*pcVar2 == '\0') {
        lVar6 = 0;
      }
      else {
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while (pcVar2[lVar6] != '\0');
      }
      FUN_180647f00(param_4,pcVar2,pcVar2 + lVar6,uVar1,0xfffffffffffffffe);
      if ((ulonglong)param_4[3] < param_4[2] + 1) {
        (**(code **)*param_4)(param_4);
      }
      *(undefined1 *)(param_4[1] + param_4[2]) = 0x3a;
      param_4[2] = param_4[2] + 1;
      FUN_180646770(*(undefined4 *)(param_2 + 0x40),param_4);
    }
    else {
      lVar5 = 0;
      lVar6 = lVar5;
      if (**(char **)(param_2 + 0x38) != '\0') {
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while ((*(char **)(param_2 + 0x38))[lVar6] != '\0');
      }
      iVar3 = 0x1f;
      if ((uVar1 | 1) != 0) {
        for (; (uVar1 | 1) >> iVar3 == 0; iVar3 = iVar3 + -1) {
        }
      }
      uVar4 = (uint)((iVar3 + 1) * 0x4d1) >> 0xc;
      FUN_18063d0a0(auStack_30,
                    (ulonglong)
                    ((uVar4 - (uVar1 < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar4 * 4))) + 1) + 1 +
                    lVar6,(longlong *)(param_1 + 8),param_4);
      pcVar2 = *(char **)(param_2 + 0x38);
      if (*pcVar2 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (pcVar2[lVar5] != '\0');
      }
      FUN_180647f00(param_4,pcVar2,pcVar2 + lVar5);
      if ((ulonglong)param_4[3] < param_4[2] + 1) {
        (**(code **)*param_4)(param_4);
      }
      *(undefined1 *)(param_4[1] + param_4[2]) = 0x3a;
      param_4[2] = param_4[2] + 1;
      FUN_180646770(*(undefined4 *)(param_2 + 0x40),param_4);
      if ((lStack_20 != 0) && (lStack_18 != 0)) {
        FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
      }
    }
  }
  return;
}

