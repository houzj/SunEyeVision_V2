
void FUN_18014b5e0(longlong param_1,longlong *param_2)

{
  uint uVar1;
  undefined2 *puVar2;
  uint uVar3;
  char *pcVar4;
  longlong lVar5;
  short *psVar6;
  short *psVar7;
  char *pcVar8;
  longlong lVar9;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar8 = *(char **)(param_1 + 8);
    psVar7 = (short *)*param_2;
    pcVar4 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar9 = 0;
    lVar5 = (longlong)pcVar4 - (longlong)pcVar8;
    if (pcVar4 < pcVar8) {
      lVar5 = lVar9;
    }
    psVar6 = psVar7;
    if (lVar5 != 0) {
      do {
        lVar9 = lVar9 + 1;
        psVar7 = psVar6 + 1;
        *psVar6 = (short)*pcVar8;
        pcVar8 = pcVar8 + 1;
        psVar6 = psVar7;
      } while (lVar9 != lVar5);
    }
    *param_2 = (longlong)psVar7;
  }
  puVar2 = (undefined2 *)*param_2;
  for (lVar5 = *(longlong *)(param_1 + 0x20); lVar5 != 0; lVar5 = lVar5 + -1) {
    *puVar2 = *(undefined2 *)(param_1 + 0x18);
    puVar2 = puVar2 + 1;
  }
  *param_2 = (longlong)puVar2;
  uVar3 = *(uint *)(*(longlong *)(param_1 + 0x28) + 0x10);
  psVar7 = puVar2 + *(int *)(param_1 + 0x30);
  pcVar8 = "0123456789abcdef";
  psVar6 = psVar7;
  if (*(char *)(*(longlong *)(*(longlong *)(param_1 + 0x28) + 8) + 0x11) != 'x') {
    pcVar8 = "0123456789ABCDEF";
  }
  do {
    psVar6[-1] = (short)pcVar8[uVar3 & 0xf];
    uVar1 = uVar3 >> 4;
    psVar6 = psVar6 + -1;
    uVar3 = uVar3 >> 4;
  } while (uVar1 != 0);
  *param_2 = (longlong)psVar7;
  return;
}

