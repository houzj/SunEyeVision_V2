
int FUN_180057bf0(undefined8 param_1,undefined4 param_2,int *param_3,int *param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  longlong *plVar6;
  char cVar7;
  int iVar8;
  int *piVar9;
  undefined8 uVar10;
  longlong lVar11;
  int *piVar12;
  int *piVar13;
  int *piVar14;
  longlong lVar15;
  int iVar16;
  undefined4 *in_stack_ffffffffffffff88;
  undefined4 uVar17;
  undefined4 local_58 [2];
  longlong local_50;
  longlong *local_48;
  undefined8 local_40;
  
  local_40 = 0xfffffffffffffffe;
  if ((param_3 == (int *)0x0) || (param_4 == (int *)0x0)) {
    iVar8 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_1801115d0(&DAT_1802b2890,&local_50,param_2);
    if (local_50 == 0) {
      iVar8 = -0x1ffffcde;
    }
    else {
      iVar8 = 0;
      memset(param_4,0,0x58484);
      iVar16 = 0;
      if (0 < *param_3) {
        lVar15 = 0;
        piVar13 = param_3 + 1;
        while (uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff88 >> 0x20), lVar15 < 0x58400
              ) {
          piVar14 = (int *)((longlong)param_4 + lVar15 + 4);
          local_58[0] = 0;
          if (piVar13 == (int *)0x0) {
            iVar8 = -0x1fffffff;
LAB_180057db9:
            cVar7 = FUN_18001dbc0(4);
            if (cVar7 != '\0') {
              uVar10 = FUN_18001db50();
              FUN_180015b40(uVar10,4,"[%s@%d] Error occurred, just break, paramName=%s",
                            "CControlDelegate::FilterGetGroupParam",CONCAT44(uVar17,0x1197),piVar13)
              ;
            }
            break;
          }
          in_stack_ffffffffffffff88 = local_58;
          iVar8 = FUN_1800a3160(local_50,piVar13,piVar14 + 0x41,0x400,in_stack_ffffffffffffff88);
          uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff88 >> 0x20);
          if (iVar8 != 0) goto LAB_180057db9;
          lVar11 = 2;
          piVar9 = piVar13;
          piVar12 = piVar14;
          do {
            uVar10 = *(undefined8 *)(piVar9 + 2);
            *(undefined8 *)piVar12 = *(undefined8 *)piVar9;
            *(undefined8 *)(piVar12 + 2) = uVar10;
            uVar10 = *(undefined8 *)(piVar9 + 6);
            *(undefined8 *)(piVar12 + 4) = *(undefined8 *)(piVar9 + 4);
            *(undefined8 *)(piVar12 + 6) = uVar10;
            uVar10 = *(undefined8 *)(piVar9 + 10);
            *(undefined8 *)(piVar12 + 8) = *(undefined8 *)(piVar9 + 8);
            *(undefined8 *)(piVar12 + 10) = uVar10;
            uVar10 = *(undefined8 *)(piVar9 + 0xe);
            *(undefined8 *)(piVar12 + 0xc) = *(undefined8 *)(piVar9 + 0xc);
            *(undefined8 *)(piVar12 + 0xe) = uVar10;
            uVar10 = *(undefined8 *)(piVar9 + 0x12);
            *(undefined8 *)(piVar12 + 0x10) = *(undefined8 *)(piVar9 + 0x10);
            *(undefined8 *)(piVar12 + 0x12) = uVar10;
            uVar10 = *(undefined8 *)(piVar9 + 0x16);
            *(undefined8 *)(piVar12 + 0x14) = *(undefined8 *)(piVar9 + 0x14);
            *(undefined8 *)(piVar12 + 0x16) = uVar10;
            iVar3 = piVar9[0x19];
            iVar4 = piVar9[0x1a];
            iVar5 = piVar9[0x1b];
            piVar12[0x18] = piVar9[0x18];
            piVar12[0x19] = iVar3;
            piVar12[0x1a] = iVar4;
            piVar12[0x1b] = iVar5;
            piVar2 = piVar12 + 0x20;
            iVar3 = piVar9[0x1d];
            iVar4 = piVar9[0x1e];
            iVar5 = piVar9[0x1f];
            piVar12[0x1c] = piVar9[0x1c];
            piVar12[0x1d] = iVar3;
            piVar12[0x1e] = iVar4;
            piVar12[0x1f] = iVar5;
            piVar9 = piVar9 + 0x20;
            lVar11 = lVar11 + -1;
            piVar12 = piVar2;
          } while (lVar11 != 0);
          *piVar2 = *piVar9;
          *param_4 = *param_4 + 1;
          cVar7 = FUN_18001dbc0(2);
          uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff88 >> 0x20);
          if (cVar7 != '\0') {
            uVar10 = FUN_18001db50();
            in_stack_ffffffffffffff88 = (undefined4 *)CONCAT44(uVar17,0x119e);
            FUN_180015b40(uVar10,2,"[%s@%d] Get %s = %s","CControlDelegate::FilterGetGroupParam",
                          in_stack_ffffffffffffff88,piVar14,piVar14 + 0x41);
          }
          iVar16 = iVar16 + 1;
          piVar13 = piVar13 + 0x61;
          lVar15 = lVar15 + 0x584;
          if (*param_3 <= iVar16) break;
        }
      }
    }
    plVar6 = local_48;
    if (local_48 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_48 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_48)(local_48);
        LOCK();
        piVar13 = (int *)((longlong)plVar6 + 0xc);
        *piVar13 = *piVar13 + -1;
        UNLOCK();
        if (*piVar13 == 0) {
          (**(code **)(*local_48 + 8))();
        }
      }
    }
  }
  return iVar8;
}

