
undefined4 FUN_180129af0(undefined8 param_1,int *param_2)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  BOOL BVar6;
  undefined8 uVar7;
  undefined4 uVar8;
  longlong local_30;
  longlong *local_28;
  longlong local_20;
  longlong *local_18;
  
  if (param_2 == (int *)0x0) {
    uVar8 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar3 = *param_2;
    if (iVar3 == -1) {
      uVar8 = 0xe0000006;
    }
    else {
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_18010aa90(&DAT_1802b2890,&local_20,iVar3);
      if (local_20 == 0) {
        uVar8 = 0xe0000302;
      }
      else {
        uVar8 = *(undefined4 *)(local_20 + 0x28);
        uVar7 = FUN_18008e6f0();
        FUN_180108f30(uVar7,&local_30,uVar8);
        if (local_30 == 0) {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            uVar7 = FUN_18001db50();
            FUN_180015b40(uVar7,4,
                          "[%s@%d] Try to stop procedure, but did not find the procedure, id=%d",
                          "CUserModuleDelegate::StopOwnerProcedure",0xc92,uVar8);
          }
          uVar8 = 0xe0000316;
        }
        else {
          BVar6 = SetEvent(*(HANDLE *)(local_30 + 0x80));
          if (BVar6 == 0) {
            GetLastError();
          }
          *(undefined1 *)(local_30 + 0x7c) = 0;
          *(undefined1 *)(local_30 + 0x128) = 1;
          uVar8 = 0;
        }
        plVar4 = local_28;
        if (local_28 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_28 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_28)(local_28);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_28 + 8))();
            }
          }
        }
      }
      plVar4 = local_18;
      if (local_18 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_18 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_18)(local_18);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_18 + 8))();
          }
        }
      }
    }
  }
  return uVar8;
}

