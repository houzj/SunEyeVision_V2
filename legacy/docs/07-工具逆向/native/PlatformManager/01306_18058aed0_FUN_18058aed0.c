
void FUN_18058aed0(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  uint uVar3;
  uint uVar4;
  char *pcVar5;
  char *pcVar6;
  longlong lVar7;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    lVar1 = *(longlong *)(param_1 + 8);
    lVar2 = *param_2;
    lVar7 = (*(longlong *)(param_1 + 0x10) - lVar1) + lVar1;
    memmove(lVar2,lVar1,lVar7);
    *param_2 = lVar7 + lVar2;
  }
  lVar2 = *(longlong *)(param_1 + 0x20);
  lVar1 = *param_2;
  func_0x000180746610(lVar1,(int)*(char *)(param_1 + 0x18),lVar2);
  lVar1 = lVar1 + lVar2;
  *param_2 = lVar1;
  pcVar5 = (char *)(*(int *)(param_1 + 0x2c) + lVar1);
  pcVar6 = pcVar5;
  uVar4 = *(uint *)(param_1 + 0x28);
  do {
    pcVar6 = pcVar6 + -1;
    *pcVar6 = ((byte)uVar4 & 7) + 0x30;
    uVar3 = uVar4 >> 3;
    uVar4 = uVar4 >> 3;
  } while (uVar3 != 0);
  *param_2 = (longlong)pcVar5;
  return;
}

