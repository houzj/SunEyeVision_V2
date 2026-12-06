
void FUN_180650850(longlong param_1,undefined8 *param_2)

{
  undefined2 *puVar1;
  char *pcVar2;
  longlong lVar3;
  undefined8 uVar4;
  short *psVar5;
  short *psVar6;
  char *pcVar7;
  longlong lVar8;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar7 = *(char **)(param_1 + 8);
    psVar6 = (short *)*param_2;
    pcVar2 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar8 = 0;
    lVar3 = (longlong)pcVar2 - (longlong)pcVar7;
    if (pcVar2 < pcVar7) {
      lVar3 = lVar8;
    }
    psVar5 = psVar6;
    if (lVar3 != 0) {
      do {
        lVar8 = lVar8 + 1;
        psVar6 = psVar5 + 1;
        *psVar5 = (short)*pcVar7;
        pcVar7 = pcVar7 + 1;
        psVar5 = psVar6;
      } while (lVar8 != lVar3);
    }
    *param_2 = psVar6;
  }
  puVar1 = (undefined2 *)*param_2;
  for (lVar3 = *(longlong *)(param_1 + 0x20); lVar3 != 0; lVar3 = lVar3 + -1) {
    *puVar1 = *(undefined2 *)(param_1 + 0x18);
    puVar1 = puVar1 + 1;
  }
  *param_2 = puVar1;
  uVar4 = FUN_18064ecc0(puVar1,*(undefined4 *)(param_1 + 0x28),*(undefined4 *)(param_1 + 0x2c),0);
  *param_2 = uVar4;
  return;
}

