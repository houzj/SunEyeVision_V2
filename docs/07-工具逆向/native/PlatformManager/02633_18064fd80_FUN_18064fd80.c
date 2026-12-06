
void FUN_18064fd80(longlong param_1,longlong *param_2)

{
  int iVar1;
  undefined2 *puVar2;
  char *pcVar3;
  longlong lVar4;
  short *psVar5;
  byte bVar6;
  short *psVar7;
  ulonglong uVar8;
  char *pcVar9;
  longlong lVar10;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar9 = *(char **)(param_1 + 8);
    psVar5 = (short *)*param_2;
    pcVar3 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar10 = 0;
    lVar4 = (longlong)pcVar3 - (longlong)pcVar9;
    if (pcVar3 < pcVar9) {
      lVar4 = lVar10;
    }
    psVar7 = psVar5;
    if (lVar4 != 0) {
      do {
        lVar10 = lVar10 + 1;
        psVar5 = psVar7 + 1;
        *psVar7 = (short)*pcVar9;
        pcVar9 = pcVar9 + 1;
        psVar7 = psVar5;
      } while (lVar10 != lVar4);
    }
    *param_2 = (longlong)psVar5;
  }
  puVar2 = (undefined2 *)*param_2;
  for (lVar4 = *(longlong *)(param_1 + 0x20); lVar4 != 0; lVar4 = lVar4 + -1) {
    *puVar2 = *(undefined2 *)(param_1 + 0x18);
    puVar2 = puVar2 + 1;
  }
  *param_2 = (longlong)puVar2;
  iVar1 = *(int *)(param_1 + 0x30);
  uVar8 = *(ulonglong *)(param_1 + 0x28);
  psVar5 = puVar2 + iVar1;
  do {
    bVar6 = (byte)uVar8;
    psVar5 = psVar5 + -1;
    uVar8 = uVar8 >> 1;
    *psVar5 = (short)(char)((bVar6 & 1) + 0x30);
  } while (uVar8 != 0);
  *param_2 = (longlong)(puVar2 + iVar1);
  return;
}

