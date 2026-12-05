
void FUN_18064fe40(longlong param_1,longlong *param_2)

{
  int iVar1;
  undefined2 *puVar2;
  byte bVar3;
  char *pcVar4;
  ulonglong uVar5;
  longlong lVar6;
  short *psVar7;
  short *psVar8;
  char *pcVar9;
  longlong lVar10;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar9 = *(char **)(param_1 + 8);
    psVar8 = (short *)*param_2;
    pcVar4 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar10 = 0;
    lVar6 = (longlong)pcVar4 - (longlong)pcVar9;
    if (pcVar4 < pcVar9) {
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
  puVar2 = (undefined2 *)*param_2;
  for (lVar6 = *(longlong *)(param_1 + 0x20); lVar6 != 0; lVar6 = lVar6 + -1) {
    *puVar2 = *(undefined2 *)(param_1 + 0x18);
    puVar2 = puVar2 + 1;
  }
  *param_2 = (longlong)puVar2;
  iVar1 = *(int *)(param_1 + 0x30);
  uVar5 = *(ulonglong *)(param_1 + 0x28);
  psVar8 = puVar2 + iVar1;
  do {
    bVar3 = (byte)uVar5;
    psVar8 = psVar8 + -1;
    uVar5 = uVar5 >> 3;
    *psVar8 = (short)(char)((bVar3 & 7) + 0x30);
  } while (uVar5 != 0);
  *param_2 = (longlong)(puVar2 + iVar1);
  return;
}

