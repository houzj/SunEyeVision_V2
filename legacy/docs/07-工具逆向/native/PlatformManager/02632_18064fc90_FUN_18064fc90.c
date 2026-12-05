
void FUN_18064fc90(longlong param_1,longlong *param_2)

{
  undefined2 *puVar1;
  char *pcVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong lVar5;
  short *psVar6;
  short *psVar7;
  undefined *puVar8;
  char *pcVar9;
  longlong lVar10;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar9 = *(char **)(param_1 + 8);
    psVar7 = (short *)*param_2;
    pcVar2 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar10 = 0;
    lVar5 = (longlong)pcVar2 - (longlong)pcVar9;
    if (pcVar2 < pcVar9) {
      lVar5 = lVar10;
    }
    psVar6 = psVar7;
    if (lVar5 != 0) {
      do {
        lVar10 = lVar10 + 1;
        psVar7 = psVar6 + 1;
        *psVar6 = (short)*pcVar9;
        pcVar9 = pcVar9 + 1;
        psVar6 = psVar7;
      } while (lVar10 != lVar5);
    }
    *param_2 = (longlong)psVar7;
  }
  puVar1 = (undefined2 *)*param_2;
  for (lVar5 = *(longlong *)(param_1 + 0x20); lVar5 != 0; lVar5 = lVar5 + -1) {
    *puVar1 = *(undefined2 *)(param_1 + 0x18);
    puVar1 = puVar1 + 1;
  }
  *param_2 = (longlong)puVar1;
  uVar3 = *(ulonglong *)(*(longlong *)(param_1 + 0x28) + 0x10);
  psVar7 = puVar1 + *(int *)(param_1 + 0x30);
  puVar8 = &UNK_1807ca2b8;
  psVar6 = psVar7;
  if (*(char *)(*(longlong *)(*(longlong *)(param_1 + 0x28) + 8) + 0x11) != 'x') {
    puVar8 = &UNK_1807ca2a0;
  }
  do {
    uVar4 = uVar3 >> 4;
    psVar6[-1] = (short)(char)puVar8[(uint)uVar3 & 0xf];
    uVar3 = uVar4;
    psVar6 = psVar6 + -1;
  } while (uVar4 != 0);
  *param_2 = (longlong)psVar7;
  return;
}

