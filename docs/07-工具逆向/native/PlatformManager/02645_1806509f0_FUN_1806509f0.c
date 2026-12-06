
void FUN_1806509f0(longlong param_1,longlong *param_2)

{
  int iVar1;
  undefined2 *puVar2;
  byte bVar3;
  char *pcVar4;
  longlong lVar5;
  short *psVar6;
  uint uVar7;
  short *psVar8;
  char *pcVar9;
  longlong lVar10;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar9 = *(char **)(param_1 + 8);
    psVar6 = (short *)*param_2;
    pcVar4 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar10 = 0;
    lVar5 = (longlong)pcVar4 - (longlong)pcVar9;
    if (pcVar4 < pcVar9) {
      lVar5 = lVar10;
    }
    psVar8 = psVar6;
    if (lVar5 != 0) {
      do {
        lVar10 = lVar10 + 1;
        psVar6 = psVar8 + 1;
        *psVar8 = (short)*pcVar9;
        pcVar9 = pcVar9 + 1;
        psVar8 = psVar6;
      } while (lVar10 != lVar5);
    }
    *param_2 = (longlong)psVar6;
  }
  puVar2 = (undefined2 *)*param_2;
  for (lVar5 = *(longlong *)(param_1 + 0x20); lVar5 != 0; lVar5 = lVar5 + -1) {
    *puVar2 = *(undefined2 *)(param_1 + 0x18);
    puVar2 = puVar2 + 1;
  }
  *param_2 = (longlong)puVar2;
  iVar1 = *(int *)(param_1 + 0x2c);
  uVar7 = *(uint *)(param_1 + 0x28);
  psVar6 = puVar2 + iVar1;
  do {
    psVar6 = psVar6 + -1;
    bVar3 = (byte)uVar7;
    uVar7 = uVar7 >> 1;
    *psVar6 = (short)(char)((bVar3 & 1) + 0x30);
  } while (uVar7 != 0);
  *param_2 = (longlong)(puVar2 + iVar1);
  return;
}

