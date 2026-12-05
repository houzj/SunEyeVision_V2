
void FUN_18058ae30(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  char *pcVar3;
  char *pcVar4;
  byte bVar5;
  uint uVar6;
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
  uVar6 = *(uint *)(param_1 + 0x28);
  pcVar3 = (char *)(*(int *)(param_1 + 0x2c) + lVar1);
  pcVar4 = pcVar3;
  do {
    pcVar4 = pcVar4 + -1;
    bVar5 = (byte)uVar6;
    uVar6 = uVar6 >> 1;
    *pcVar4 = (bVar5 & 1) + 0x30;
  } while (uVar6 != 0);
  *param_2 = (longlong)pcVar3;
  return;
}

