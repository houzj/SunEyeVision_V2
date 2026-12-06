
char FUN_180163270(longlong *param_1,int param_2)

{
  short *psVar1;
  char cVar2;
  char *pcVar3;
  char *pcVar4;
  uint uVar5;
  byte bVar6;
  longlong lVar7;
  longlong lVar8;
  uint uVar9;
  char *pcVar10;
  bool bVar11;
  
  lVar8 = 0;
  do {
    uVar9 = *(uint *)((longlong)param_1 + 0x9c);
    if (uVar9 < 0x103) {
      FUN_1801635b0(param_1);
      uVar9 = *(uint *)((longlong)param_1 + 0x9c);
      if ((uVar9 < 0x103) && (param_2 == 0)) {
        return '\0';
      }
      if (uVar9 == 0) {
        *(undefined4 *)((longlong)param_1 + 0x170c) = 0;
        if (param_2 == 4) {
          uVar9 = *(uint *)((longlong)param_1 + 0x84);
          if (-1 < (int)uVar9) {
            lVar8 = (ulonglong)uVar9 + param_1[10];
          }
          FUN_180165e30(param_1,lVar8,*(int *)((longlong)param_1 + 0x94) - uVar9,1);
          *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
          FUN_1801637c0(*param_1);
          return (*(int *)(*param_1 + 0x18) != 0) + '\x02';
        }
        if (*(int *)((longlong)param_1 + 0x16f4) != 0) {
          uVar9 = *(uint *)((longlong)param_1 + 0x84);
          if (-1 < (int)uVar9) {
            lVar8 = (ulonglong)uVar9 + param_1[10];
          }
          FUN_180165e30(param_1,lVar8,*(int *)((longlong)param_1 + 0x94) - uVar9,0);
          *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
          FUN_1801637c0(*param_1);
          if (*(int *)(*param_1 + 0x18) == 0) {
            return '\0';
          }
        }
        return '\x01';
      }
    }
    *(undefined4 *)(param_1 + 0x11) = 0;
    if ((2 < uVar9) && (*(uint *)((longlong)param_1 + 0x94) != 0)) {
      pcVar10 = (char *)(param_1[10] + (ulonglong)*(uint *)((longlong)param_1 + 0x94));
      cVar2 = pcVar10[-1];
      if ((cVar2 == *pcVar10) && ((cVar2 == pcVar10[1] && (cVar2 == pcVar10[2])))) {
        pcVar3 = pcVar10 + 2;
        do {
          pcVar4 = pcVar3 + 1;
          if (((((cVar2 != pcVar3[1]) || (pcVar4 = pcVar3 + 2, cVar2 != pcVar3[2])) ||
               (pcVar4 = pcVar3 + 3, cVar2 != pcVar3[3])) ||
              ((pcVar4 = pcVar3 + 4, cVar2 != pcVar3[4] || (pcVar4 = pcVar3 + 5, cVar2 != pcVar3[5])
               ))) || ((pcVar4 = pcVar3 + 6, cVar2 != pcVar3[6] ||
                       ((pcVar4 = pcVar3 + 7, cVar2 != pcVar3[7] ||
                        (pcVar4 = pcVar3 + 8, cVar2 != pcVar3[8])))))) break;
          pcVar3 = pcVar4;
        } while (pcVar4 < pcVar10 + 0x102);
        uVar5 = ((int)pcVar4 - (int)(pcVar10 + 0x102)) + 0x102;
        if (uVar9 < uVar5) {
          uVar5 = uVar9;
        }
        *(uint *)(param_1 + 0x11) = uVar5;
      }
    }
    if (*(uint *)(param_1 + 0x11) < 3) {
      bVar6 = *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x94) + param_1[10]);
      *(undefined2 *)(param_1[0x2df] + (ulonglong)*(uint *)((longlong)param_1 + 0x16f4) * 2) = 0;
      *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x16f4) + param_1[0x2dd]) = bVar6;
      *(int *)((longlong)param_1 + 0x16f4) = *(int *)((longlong)param_1 + 0x16f4) + 1;
      psVar1 = (short *)((longlong)param_1 + (ulonglong)bVar6 * 4 + 0xbc);
      *psVar1 = *psVar1 + 1;
      bVar11 = *(int *)((longlong)param_1 + 0x16f4) == (int)param_1[0x2de] + -1;
      *(int *)((longlong)param_1 + 0x9c) = *(int *)((longlong)param_1 + 0x9c) + -1;
      *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + 1;
    }
    else {
      lVar7 = param_1[0x11];
      *(undefined2 *)(param_1[0x2df] + (ulonglong)*(uint *)((longlong)param_1 + 0x16f4) * 2) = 1;
      bVar6 = (char)lVar7 - 3;
      *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x16f4) + param_1[0x2dd]) = bVar6;
      *(int *)((longlong)param_1 + 0x16f4) = *(int *)((longlong)param_1 + 0x16f4) + 1;
      psVar1 = (short *)((longlong)param_1 + (ulonglong)(byte)(&DAT_1802078d0)[bVar6] * 4 + 0x4c0);
      *psVar1 = *psVar1 + 1;
      psVar1 = (short *)((longlong)param_1 + (ulonglong)DAT_1802079d0 * 4 + 0x9b0);
      *psVar1 = *psVar1 + 1;
      bVar11 = *(int *)((longlong)param_1 + 0x16f4) == (int)param_1[0x2de] + -1;
      lVar7 = param_1[0x11];
      *(undefined4 *)(param_1 + 0x11) = 0;
      *(int *)((longlong)param_1 + 0x9c) = *(int *)((longlong)param_1 + 0x9c) - (int)lVar7;
      *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + (int)lVar7;
    }
    if (bVar11) {
      uVar9 = *(uint *)((longlong)param_1 + 0x84);
      lVar7 = lVar8;
      if (-1 < (int)uVar9) {
        lVar7 = (ulonglong)uVar9 + param_1[10];
      }
      FUN_180165e30(param_1,lVar7,*(int *)((longlong)param_1 + 0x94) - uVar9,0);
      *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
      FUN_1801637c0(*param_1);
      if (*(int *)(*param_1 + 0x18) == 0) {
        return '\0';
      }
    }
  } while( true );
}

