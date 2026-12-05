
void FUN_18014c020(longlong param_1,undefined8 *param_2)

{
  undefined2 *puVar1;
  char *pcVar2;
  longlong lVar3;
  short *psVar4;
  short *psVar5;
  char *pcVar6;
  longlong lVar7;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar6 = *(char **)(param_1 + 8);
    psVar5 = (short *)*param_2;
    pcVar2 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar7 = 0;
    lVar3 = (longlong)pcVar2 - (longlong)pcVar6;
    if (pcVar2 < pcVar6) {
      lVar3 = lVar7;
    }
    psVar4 = psVar5;
    if (lVar3 != 0) {
      do {
        lVar7 = lVar7 + 1;
        psVar5 = psVar4 + 1;
        *psVar4 = (short)*pcVar6;
        pcVar6 = pcVar6 + 1;
        psVar4 = psVar5;
      } while (lVar7 != lVar3);
    }
    *param_2 = psVar5;
  }
  puVar1 = (undefined2 *)*param_2;
  for (lVar3 = *(longlong *)(param_1 + 0x20); lVar3 != 0; lVar3 = lVar3 + -1) {
    *puVar1 = *(undefined2 *)(param_1 + 0x18);
    puVar1 = puVar1 + 1;
  }
  *param_2 = puVar1;
  FUN_18014bf70(param_1 + 0x28,param_2);
  return;
}

