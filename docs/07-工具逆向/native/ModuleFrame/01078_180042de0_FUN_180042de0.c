
undefined4 FUN_180042de0(undefined8 param_1,undefined4 param_2,int *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  char cVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  int iVar8;
  undefined8 in_stack_ffffffffffffffa0;
  undefined4 uVar9;
  longlong local_40;
  longlong *local_38;
  longlong local_30;
  longlong *local_28;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  if (param_3 == (int *)0x0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,"[%s@%d] param value is null","CControlDelegate::GetModuleAllParam",
                    0x2df);
    }
    uVar6 = 0xe0000001;
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_18010aa90(&DAT_1802b2890,&local_30,param_2);
    if (local_30 == 0) {
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_180110c70(&DAT_1802b2890,&local_40,param_2);
      plVar3 = local_38;
      if (local_40 == 0) {
        if (local_38 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_38 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_38)(local_38);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_38 + 8))();
            }
          }
        }
        uVar7 = FUN_18008e6f0();
        cVar5 = FUN_180110a80(uVar7,param_2);
        if (cVar5 == '\0') {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            uVar7 = FUN_18001db50();
            FUN_180015b40(uVar7,4,"[%s@%d] Did not find the module node, moduleId=%d",
                          "CControlDelegate::GetModuleAllParam",0x2f0,CONCAT44(uVar9,param_2));
          }
          uVar6 = 0xe0000302;
        }
        else {
          uVar6 = FUN_180057e50();
        }
      }
      else {
        if (local_38 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_38 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_38)(local_38);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_38 + 8))();
            }
          }
        }
        uVar6 = FUN_180057960();
      }
    }
    else {
      memset(param_3,0,0x58484);
      plVar3 = *(longlong **)(local_30 + 0x128);
      if (plVar3 == (longlong *)0x0) {
        uVar6 = 0xe0000318;
      }
      else {
        piVar2 = (int *)(local_30 + 0x140);
        LOCK();
        *piVar2 = *piVar2 + 1;
        UNLOCK();
        uVar6 = (**(code **)(*plVar3 + 0x20))(plVar3,param_3);
        LOCK();
        *piVar2 = *piVar2 + -1;
        UNLOCK();
      }
      cVar5 = FUN_18001dbc0(1);
      if (cVar5 != '\0') {
        uVar7 = FUN_18001db50();
        FUN_180015b40(uVar7,1,"[%s@%d] param list number=%d, detail:",
                      "CControlDelegate::GetModuleAllParam",0x300,CONCAT44(uVar9,*param_3));
      }
      iVar8 = 0;
      if (0 < *param_3) {
        do {
          cVar5 = FUN_18001dbc0(1);
          if (cVar5 != '\0') {
            uVar7 = FUN_18001db50();
            FUN_180015b40(uVar7,1,"[%s@%d] %s = %s","CControlDelegate::GetModuleAllParam",0x304,
                          param_3 + (longlong)iVar8 * 0x161 + 1,
                          param_3 + (longlong)iVar8 * 0x161 + 1 + 0x41);
          }
          iVar8 = iVar8 + 1;
        } while (iVar8 < *param_3);
      }
    }
    plVar3 = local_28;
    if (local_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_28 + 1;
      lVar4 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar4 == 1) {
        (**(code **)*local_28)(local_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        iVar8 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar8 == 1) {
          (**(code **)(*local_28 + 8))();
        }
      }
    }
  }
  return uVar6;
}

