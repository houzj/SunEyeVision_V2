
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

char * FUN_1800011c8(longlong param_1,char *param_2)

{
  char *pcVar1;
  char cVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  bool bVar7;
  double dVar8;
  double dVar9;
  undefined4 uVar10;
  undefined4 uVar11;
  
  iVar5 = 0;
  dVar8 = 0.0;
  iVar6 = 1;
  uVar10 = SUB84(_UNK_180776608,0);
  uVar11 = (undefined4)((ulonglong)_UNK_180776608 >> 0x20);
  dVar9 = 0.0;
  if (*param_2 == '-') {
    uVar10 = (undefined4)_UNK_180776600;
    uVar11 = (undefined4)((ulonglong)_UNK_180776600 >> 0x20);
    param_2 = param_2 + 1;
  }
  if (*param_2 == '0') {
    param_2 = param_2 + 1;
  }
  cVar3 = *param_2;
  bVar7 = SBORROW1(cVar3,'1');
  cVar2 = cVar3 + -0x31;
  while ((bVar7 == cVar2 < '\0' && (cVar3 < ':'))) {
    iVar4 = (int)cVar3;
    param_2 = param_2 + 1;
    cVar3 = *param_2;
    bVar7 = SBORROW1(cVar3,'0');
    cVar2 = cVar3 + -0x30;
    dVar8 = (double)(iVar4 + -0x30) + dVar8 * _UNK_1807765f8;
  }
  if (((*param_2 == '.') && (pcVar1 = param_2 + 1, '/' < *pcVar1)) && (*pcVar1 < ':')) {
    cVar3 = *pcVar1;
    param_2 = pcVar1;
    do {
      iVar4 = (int)cVar3;
      param_2 = param_2 + 1;
      dVar9 = dVar9 - _UNK_180776608;
      cVar3 = *param_2;
      dVar8 = (double)(iVar4 + -0x30) + dVar8 * _UNK_1807765f8;
      if (cVar3 < '0') break;
    } while (cVar3 < ':');
  }
  if ((*param_2 == 'e') || (*param_2 == 'E')) {
    param_2 = param_2 + 1;
    iVar6 = 1;
    if (*param_2 != '+') {
      if (*param_2 != '-') goto code_r0x0001800012cd;
      iVar6 = -1;
    }
    while( true ) {
      param_2 = param_2 + 1;
code_r0x0001800012cd:
      cVar3 = *param_2;
      if ((cVar3 < '0') || ('9' < cVar3)) break;
      iVar5 = cVar3 + -0x30 + iVar5 * 10;
    }
  }
  dVar9 = (double)func_0x000180746694(_UNK_1807765f8,(double)(iVar6 * iVar5) + dVar9);
  dVar9 = dVar9 * (double)CONCAT44(uVar11,uVar10) * dVar8;
  *(undefined4 *)(param_1 + 0x18) = 3;
  *(double *)(param_1 + 0x30) = dVar9;
  *(int *)(param_1 + 0x28) = (int)dVar9;
  return param_2;
}

