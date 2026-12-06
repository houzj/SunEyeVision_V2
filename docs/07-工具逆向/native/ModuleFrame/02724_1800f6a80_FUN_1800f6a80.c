
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800f6a80(longlong param_1,longlong *param_2,int param_3,undefined8 *param_4,
                 longlong *param_5,longlong *param_6,longlong param_7,longlong *param_8)

{
  int *piVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined8 uVar8;
  undefined1 auStack_f8 [32];
  longlong local_d8;
  longlong *local_d0;
  longlong *local_c8;
  undefined1 *local_c0;
  longlong *local_b8;
  longlong local_b0;
  undefined8 *local_a8;
  longlong local_a0;
  longlong local_98;
  undefined4 local_90;
  longlong local_88;
  longlong *local_80;
  undefined8 local_78;
  longlong local_70 [2];
  undefined8 local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_78 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  local_b8 = param_6;
  local_b0 = param_7;
  local_90 = 0;
  lVar2 = *(longlong *)(param_1 + 0x40);
  local_a8 = param_4;
  lVar6 = FUN_1800202d0(param_1 + 0x40);
  if ((lVar6 == *(longlong *)(param_1 + 0x40)) ||
     (iVar4 = FUN_180020a60(param_2,lVar6 + 0x20), iVar4 < 0)) {
    local_98 = *(longlong *)(param_1 + 0x40);
    plVar7 = &local_98;
  }
  else {
    local_a0 = lVar6;
    plVar7 = &local_a0;
  }
  if (*plVar7 == lVar2) {
    return -0x1ffffcec;
  }
  FUN_1800f7d40(param_1,&local_88,param_2);
  if (local_88 == 0) {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (longlong *)*param_2;
      }
      uVar8 = FUN_18001db50();
      local_d8 = CONCAT44(local_d8._4_4_,0x366);
      local_d0 = param_2;
      FUN_180015b40(uVar8,4,"[%s@%d] Can\'t find pModuleRstUnit [%s]","CSingleModuleRst::GetValue");
    }
    iVar4 = -0x1ffffffd;
    goto LAB_1800f6e07;
  }
  local_58 = 0xf;
  local_60 = 0;
  local_70[0]._0_1_ = 0;
  if (param_3 < 0) {
    iVar4 = -0x1fffffec;
LAB_1800f6be1:
    cVar3 = FUN_18001dbc0(1);
    if (cVar3 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (longlong *)*param_2;
      }
      uVar8 = FUN_18001db50();
      local_c0 = (undefined1 *)CONCAT44(local_c0._4_4_,iVar4);
      local_c8 = (longlong *)CONCAT44(local_c8._4_4_,param_3);
      local_d8 = CONCAT44(local_d8._4_4_,0x36e);
      local_d0 = param_2;
      FUN_180015b40(uVar8,1,"[%s@%d] Error, Can\'t find ImagePair  Name[%s],nIndex[%d],err[%x]",
                    "CSingleModuleRst::GetValue");
    }
  }
  else {
    lVar2 = *(longlong *)(local_88 + 0x10);
    if (lVar2 == 0) {
      iVar4 = -0x1ffffcec;
      goto LAB_1800f6be1;
    }
    iVar5 = *(int *)(lVar2 + 0x30);
    *(int *)local_b8 = iVar5;
    if (param_3 < iVar5) {
      plVar7 = *(longlong **)(*(longlong *)(lVar2 + 0x38) + 8 + (longlong)param_3 * 8);
      if (local_70 != plVar7) {
        FUN_180006470(local_70,plVar7,0,0xffffffffffffffff);
      }
    }
    else {
      iVar4 = -0x1fffffec;
      if (iVar5 == 0) {
        iVar4 = -0x1ffffcec;
      }
      if (iVar4 != 0) goto LAB_1800f6be1;
    }
    iVar4 = 0;
    local_b8 = (longlong *)0x0;
    if (local_b0 == 0) {
      plVar7 = local_70;
      if (0xf < local_58) {
        plVar7 = (longlong *)CONCAT71(local_70[0]._1_7_,(undefined1)local_70[0]);
      }
      iVar5 = sscanf_s((char *)plVar7,"%d_%p");
      if (iVar5 != 2) {
        cVar3 = FUN_18001dbc0(4);
        if (cVar3 != '\0') {
          plVar7 = local_70;
          if (0xf < local_58) {
            plVar7 = (longlong *)CONCAT71(local_70[0]._1_7_,(undefined1)local_70[0]);
          }
          uVar8 = FUN_18001db50();
          local_d8 = CONCAT44(local_d8._4_4_,899);
          local_d0 = plVar7;
          FUN_180015b40(uVar8,4,"[%s@%d] %s parse fail","CSingleModuleRst::GetValue");
        }
        goto LAB_1800f6d64;
      }
    }
    else {
      plVar7 = local_70;
      if (0xf < local_58) {
        plVar7 = (longlong *)CONCAT71(local_70[0]._1_7_,(undefined1)local_70[0]);
      }
      local_d0 = param_8;
      local_d8 = local_b0;
      iVar5 = sscanf_s((char *)plVar7,"%d_%p_%s");
      if (iVar5 != 3) {
        cVar3 = FUN_18001dbc0(4);
        if (cVar3 != '\0') {
          plVar7 = local_70;
          if (0xf < local_58) {
            plVar7 = (longlong *)CONCAT71(local_70[0]._1_7_,(undefined1)local_70[0]);
          }
          uVar8 = FUN_18001db50();
          local_c8 = param_8;
          local_d8 = CONCAT44(local_d8._4_4_,0x37b);
          local_d0 = plVar7;
          FUN_180015b40(uVar8,4,"[%s@%d] %s parse fail, NameLen = %d","CSingleModuleRst::GetValue");
        }
LAB_1800f6d64:
        iVar4 = -0x1fffffe8;
      }
    }
    if ((*param_5 == 0) || (local_b8 == (longlong *)0x0)) {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        plVar7 = local_70;
        if (0xf < local_58) {
          plVar7 = (longlong *)CONCAT71(local_70[0]._1_7_,(undefined1)local_70[0]);
        }
        uVar8 = FUN_18001db50();
        local_c8 = local_b8;
        local_d0 = (longlong *)*param_5;
        local_d8 = CONCAT44(local_d8._4_4_,0x38a);
        local_c0 = (undefined1 *)plVar7;
        FUN_180015b40(uVar8,4,
                      "[%s@%d] Parse pointsetPair fail, nDataLen=[%llu],llAddress=[%llu],pari=[%s]",
                      "CSingleModuleRst::GetValue");
      }
      iVar4 = -0x1ffffffc;
    }
    else {
      *local_a8 = local_b8;
    }
  }
  if (0xf < local_58) {
    operator_delete((void *)CONCAT71(local_70[0]._1_7_,(undefined1)local_70[0]));
  }
  local_58 = 0xf;
  local_60 = 0;
  local_70[0]._0_1_ = 0;
LAB_1800f6e07:
  if (local_80 != (longlong *)0x0) {
    LOCK();
    plVar7 = local_80 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
      (**(code **)*local_80)(local_80);
      LOCK();
      piVar1 = (int *)((longlong)local_80 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_80 + 8))(local_80);
      }
    }
  }
  return iVar4;
}

