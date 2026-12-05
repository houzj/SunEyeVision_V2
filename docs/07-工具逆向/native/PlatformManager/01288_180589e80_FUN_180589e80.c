
void FUN_180589e80(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined *puVar5;
  longlong lVar6;
  undefined1 *puVar7;
  undefined1 *puVar8;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    lVar1 = *(longlong *)(param_1 + 8);
    lVar2 = *param_2;
    lVar6 = (*(longlong *)(param_1 + 0x10) - lVar1) + lVar1;
    memmove(lVar2,lVar1,lVar6);
    *param_2 = lVar6 + lVar2;
  }
  lVar2 = *(longlong *)(param_1 + 0x20);
  lVar1 = *param_2;
  func_0x000180746610(lVar1,(int)*(char *)(param_1 + 0x18),lVar2);
  lVar1 = lVar1 + lVar2;
  *param_2 = lVar1;
  uVar3 = *(ulonglong *)(*(longlong *)(param_1 + 0x28) + 0x10);
  puVar7 = (undefined1 *)(*(int *)(param_1 + 0x30) + lVar1);
  puVar5 = &UNK_1807ca2b8;
  puVar8 = puVar7;
  if (*(char *)(*(longlong *)(*(longlong *)(param_1 + 0x28) + 8) + 0x11) != 'x') {
    puVar5 = &UNK_1807ca2a0;
  }
  do {
    uVar4 = uVar3 >> 4;
    puVar8[-1] = puVar5[(uint)uVar3 & 0xf];
    uVar3 = uVar4;
    puVar8 = puVar8 + -1;
  } while (uVar4 != 0);
  *param_2 = (longlong)puVar7;
  return;
}

