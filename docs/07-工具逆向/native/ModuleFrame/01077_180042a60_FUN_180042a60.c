
int FUN_180042a60(longlong param_1,undefined4 param_2,int *param_3,int *param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  int *piVar10;
  longlong lVar11;
  int *piVar12;
  longlong lVar13;
  int iVar14;
  int *piVar15;
  int *piVar16;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 local_res18 [2];
  undefined4 *in_stack_ffffffffffffff98;
  undefined4 uVar17;
  undefined8 in_stack_ffffffffffffffa0;
  undefined4 uVar18;
  longlong local_38;
  longlong *local_30;
  
  uVar18 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
  if ((param_3 == (int *)0x0) || (param_4 == (int *)0x0)) {
    cVar7 = FUN_18001dbc0(4);
    if (cVar7 != '\0') {
      uVar9 = FUN_18001db50();
      FUN_180015b40(uVar9,4,"[%s@%d] param value is null","CControlDelegate::GetModuleParam",
                    CONCAT44(uVar17,0x29d));
    }
    iVar8 = -0x1fffffff;
  }
  else if (*(char *)(param_1 + 0x22) == '\0') {
    uVar9 = FUN_18008e6f0();
    FUN_18010aa90(uVar9,&local_38,param_2);
    uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
    if (local_38 == 0) {
      uVar9 = FUN_18008e6f0();
      cVar7 = FUN_180110a00(uVar9,param_2);
      if (cVar7 == '\0') {
        uVar9 = FUN_18008e6f0();
        cVar7 = FUN_180110a80(uVar9,param_2);
        if (cVar7 == '\0') {
          cVar7 = FUN_18001dbc0(4);
          if (cVar7 != '\0') {
            uVar9 = FUN_18001db50();
            FUN_180015b40(uVar9,4,"[%s@%d] Did not find the module node, moduleId=%d",
                          "CControlDelegate::GetModuleParam",CONCAT44(uVar17,0x2b4),
                          CONCAT44(uVar18,param_2));
          }
          iVar8 = -0x1ffffcfe;
        }
        else {
          iVar8 = FUN_180057bf0(extraout_XMM0_Da_00,param_2,param_3,param_4);
        }
      }
      else {
        iVar8 = FUN_180057700(extraout_XMM0_Da,param_2,param_3,param_4);
      }
    }
    else {
      iVar8 = 0;
      memset(param_4,0,0x58484);
      iVar14 = 0;
      if (0 < *param_3) {
        lVar13 = 0;
        piVar16 = param_3 + 1;
        while (lVar13 < 0x58400) {
          piVar15 = (int *)((longlong)param_4 + lVar13 + 4);
          local_res18[0] = 0;
          plVar3 = *(longlong **)(local_38 + 0x128);
          if (plVar3 == (longlong *)0x0) {
            iVar8 = -0x1ffffce8;
          }
          else {
            piVar10 = (int *)(local_38 + 0x140);
            LOCK();
            *piVar10 = *piVar10 + 1;
            UNLOCK();
            in_stack_ffffffffffffff98 = local_res18;
            iVar8 = (**(code **)(*plVar3 + 0x10))
                              (plVar3,piVar16,piVar15 + 0x41,0x400,in_stack_ffffffffffffff98);
            LOCK();
            *piVar10 = *piVar10 + -1;
            UNLOCK();
          }
          uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
          if (iVar8 != 0) {
            cVar7 = FUN_18001dbc0(4);
            if (cVar7 != '\0') {
              uVar9 = FUN_18001db50();
              FUN_180015b40(uVar9,4,"[%s@%d] Error occurred, just break, paramName=%s",
                            "CControlDelegate::GetModuleParam",CONCAT44(uVar17,0x2ce),piVar16);
            }
            break;
          }
          lVar11 = 2;
          piVar10 = piVar16;
          piVar12 = piVar15;
          do {
            uVar9 = *(undefined8 *)(piVar10 + 2);
            *(undefined8 *)piVar12 = *(undefined8 *)piVar10;
            *(undefined8 *)(piVar12 + 2) = uVar9;
            uVar9 = *(undefined8 *)(piVar10 + 6);
            *(undefined8 *)(piVar12 + 4) = *(undefined8 *)(piVar10 + 4);
            *(undefined8 *)(piVar12 + 6) = uVar9;
            uVar9 = *(undefined8 *)(piVar10 + 10);
            *(undefined8 *)(piVar12 + 8) = *(undefined8 *)(piVar10 + 8);
            *(undefined8 *)(piVar12 + 10) = uVar9;
            uVar9 = *(undefined8 *)(piVar10 + 0xe);
            *(undefined8 *)(piVar12 + 0xc) = *(undefined8 *)(piVar10 + 0xc);
            *(undefined8 *)(piVar12 + 0xe) = uVar9;
            uVar9 = *(undefined8 *)(piVar10 + 0x12);
            *(undefined8 *)(piVar12 + 0x10) = *(undefined8 *)(piVar10 + 0x10);
            *(undefined8 *)(piVar12 + 0x12) = uVar9;
            uVar9 = *(undefined8 *)(piVar10 + 0x16);
            *(undefined8 *)(piVar12 + 0x14) = *(undefined8 *)(piVar10 + 0x14);
            *(undefined8 *)(piVar12 + 0x16) = uVar9;
            iVar4 = piVar10[0x19];
            iVar5 = piVar10[0x1a];
            iVar6 = piVar10[0x1b];
            piVar12[0x18] = piVar10[0x18];
            piVar12[0x19] = iVar4;
            piVar12[0x1a] = iVar5;
            piVar12[0x1b] = iVar6;
            piVar2 = piVar12 + 0x20;
            iVar4 = piVar10[0x1d];
            iVar5 = piVar10[0x1e];
            iVar6 = piVar10[0x1f];
            piVar12[0x1c] = piVar10[0x1c];
            piVar12[0x1d] = iVar4;
            piVar12[0x1e] = iVar5;
            piVar12[0x1f] = iVar6;
            piVar10 = piVar10 + 0x20;
            lVar11 = lVar11 + -1;
            piVar12 = piVar2;
          } while (lVar11 != 0);
          *piVar2 = *piVar10;
          *param_4 = *param_4 + 1;
          cVar7 = FUN_18001dbc0(1);
          uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
          if (cVar7 != '\0') {
            uVar9 = FUN_18001db50();
            in_stack_ffffffffffffff98 = (undefined4 *)CONCAT44(uVar17,0x2d5);
            FUN_180015b40(uVar9,1,"[%s@%d] Get %s = %s","CControlDelegate::GetModuleParam",
                          in_stack_ffffffffffffff98,piVar15,piVar15 + 0x41);
          }
          iVar14 = iVar14 + 1;
          piVar16 = piVar16 + 0x61;
          lVar13 = lVar13 + 0x584;
          if (*param_3 <= iVar14) break;
        }
      }
    }
    plVar3 = local_30;
    if (local_30 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_30 + 1;
      lVar13 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar13 == 1) {
        (**(code **)*local_30)(local_30);
        LOCK();
        piVar16 = (int *)((longlong)plVar3 + 0xc);
        iVar14 = *piVar16;
        *piVar16 = *piVar16 + -1;
        UNLOCK();
        if (iVar14 == 1) {
          (**(code **)(*local_30 + 8))();
        }
      }
    }
  }
  else {
    cVar7 = FUN_18001dbc0(4);
    if (cVar7 != '\0') {
      uVar9 = FUN_18001db50();
      FUN_180015b40(uVar9,4,"[%s@%d] Get module param failed, closing solution now",
                    "CControlDelegate::GetModuleParam",CONCAT44(uVar17,0x2a3));
    }
    iVar8 = -0x1fffffe3;
  }
  return iVar8;
}

