
void FUN_180650ab0(longlong param_1,longlong *param_2)

{
  int iVar1;
  uint uVar2;
  undefined2 *puVar3;
  uint uVar4;
  char *pcVar5;
  longlong lVar6;
  short *psVar7;
  short *psVar8;
  char *pcVar9;
  longlong lVar10;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar9 = *(char **)(param_1 + 8);
    psVar8 = (short *)*param_2;
    pcVar5 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar10 = 0;
    lVar6 = (longlong)pcVar5 - (longlong)pcVar9;
    if (pcVar5 < pcVar9) {
      lVar6 = lVar10;
    }
    psVar7 = psVar8;
    if (lVar6 != 0) {
      do {
        lVar10 = lVar10 + 1;
        psVar8 = psVar7 + 1;
        *psVar7 = (short)*pcVar9;
        pcVar9 = pcVar9 + 1;
        psVar7 = psVar8;
      } while (lVar10 != lVar6);
    }
    *param_2 = (longlong)psVar8;
  }
  puVar3 = (undefined2 *)*param_2;
  for (lVar6 = *(longlong *)(param_1 + 0x20); lVar6 != 0; lVar6 = lVar6 + -1) {
    *puVar3 = *(undefined2 *)(param_1 + 0x18);
    puVar3 = puVar3 + 1;
  }
  *param_2 = (longlong)puVar3;
  iVar1 = *(int *)(param_1 + 0x2c);
  psVar8 = puVar3 + iVar1;
  uVar4 = *(uint *)(param_1 + 0x28);
  do {
    psVar8 = psVar8 + -1;
    *psVar8 = (short)(char)(((byte)uVar4 & 7) + 0x30);
    uVar2 = uVar4 >> 3;
    uVar4 = uVar4 >> 3;
  } while (uVar2 != 0);
  *param_2 = (longlong)(puVar3 + iVar1);
  return;
}

