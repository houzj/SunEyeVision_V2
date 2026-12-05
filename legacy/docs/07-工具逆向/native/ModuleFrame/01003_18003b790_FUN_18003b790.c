
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_18003b790(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined4 uVar7;
  undefined1 auStack_b8 [32];
  int *local_98;
  undefined4 *local_90;
  undefined8 *local_88;
  longlong local_78;
  longlong *local_70;
  undefined4 local_68 [2];
  undefined8 local_60;
  undefined4 local_58;
  undefined1 local_54;
  undefined2 local_53;
  undefined1 local_51;
  undefined8 local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  undefined4 uVar8;
  
  local_60 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  uVar7 = 0;
  uVar8 = 0;
  cVar4 = FUN_18001e5c0();
  if (*(char *)(param_1 + 0x82) == '\0') {
    uVar7 = 2;
    if (cVar4 != '\0') {
      uVar7 = 4;
    }
  }
  else {
    local_58 = *(undefined4 *)(param_1 + 0x2c);
    local_54 = 0;
    local_53 = 0;
    local_51 = 0;
    local_50 = *(undefined8 *)(param_1 + 0xf8);
    local_68[0] = 0;
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    piVar2 = (int *)(param_1 + 0x160);
    local_90 = local_68;
    local_98 = piVar2;
    iVar5 = FUN_18011e990(&DAT_1802b3b2c,&local_58,"OutputForEnd",0);
    if (iVar5 == 0) {
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_18010aa90(&DAT_1802b2890,&local_78,*piVar2);
      plVar3 = local_70;
      if (local_78 == 0) {
        uVar7 = uVar8;
        if (local_70 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_70 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_70)(local_70);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_70 + 8))();
            }
          }
        }
      }
      else {
        if (cVar4 == '\0') {
          if (*(int *)(local_78 + 0x84) == 2) {
            uVar7 = 2;
          }
          else {
            uVar7 = 2;
            if (*(int *)(param_1 + 0xe8) == *piVar2) {
              uVar7 = 0;
            }
          }
        }
        if (local_70 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_70 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_70)(local_70);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_70 + 8))();
            }
          }
        }
      }
    }
    else {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        local_88 = (undefined8 *)FUN_18008f870(local_48,iVar5);
        if (0xf < (ulonglong)local_88[3]) {
          local_88 = (undefined8 *)*local_88;
        }
        uVar6 = FUN_18001db50();
        local_90 = (undefined4 *)CONCAT44(local_90._4_4_,*(undefined4 *)(param_1 + 0x2c));
        local_98 = (int *)CONCAT44(local_98._4_4_,0x23);
        FUN_180015b40(uVar6,4,"[%s@%d] Get related branch id failed, moduleId=%d, errCode=%s",
                      "CBranchEndNode::DoWork");
        uVar7 = uVar8;
        if (0xf < local_30) {
          operator_delete(local_48[0]);
        }
      }
    }
  }
  FUN_18001e4e0(param_1,0);
  *(undefined1 *)(param_1 + 0x81) = 0;
  *(undefined4 *)(param_1 + 0x84) = uVar7;
  return uVar7;
}

