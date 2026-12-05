
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_1800f4d30(longlong param_1,undefined8 *param_2,undefined4 param_3,longlong param_4,
             longlong param_5,undefined8 param_6,undefined8 param_7,char *param_8)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined1 auStack_128 [32];
  longlong local_108;
  char *local_100;
  undefined8 *local_f8;
  undefined1 *local_f0;
  longlong local_e8;
  longlong *local_e0;
  longlong local_d8;
  undefined8 local_d0;
  undefined1 local_c8;
  undefined1 local_c7 [127];
  ulonglong local_48;
  
  local_d0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  if ((param_4 != 0) && (param_5 != 0)) {
    if (param_8 != (char *)0x0) {
      FUN_1800f7d40(param_1,&local_e8,param_2);
      if (local_e8 == 0) {
        uVar6 = 0xe0000002;
      }
      else {
        lVar3 = param_1 + 0xf0;
        local_d8 = lVar3;
        iVar5 = _Mtx_lock(lVar3);
        if (iVar5 != 0) {
          std::_Throw_C_error(iVar5);
        }
        local_c8 = 0;
        memset(local_c7,0,0x7f);
        if ((*param_8 == '\0') && (cVar4 = FUN_18001dbc0(4), cVar4 != '\0')) {
          puVar8 = param_2;
          if (0xf < (ulonglong)param_2[3]) {
            puVar8 = (undefined8 *)*param_2;
          }
          uVar7 = FUN_18001db50();
          local_100 = (char *)CONCAT44(local_100._4_4_,*(undefined4 *)(param_1 + 0x104));
          local_108 = CONCAT44(local_108._4_4_,0x6d);
          local_f8 = puVar8;
          FUN_180015b40(uVar7,4,"[%s@%d] Module[%d] SetImage[%s] fail, shared memory name is empty",
                        "CSingleModuleRst::SetValue");
        }
        local_100 = param_8;
        local_108 = param_4;
        FUN_18009af70(&local_c8,0x80,"%d_%p_%s",param_5);
        cVar4 = FUN_18001dbc0(1);
        if (cVar4 != '\0') {
          if (0xf < (ulonglong)param_2[3]) {
            param_2 = (undefined8 *)*param_2;
          }
          uVar7 = FUN_18001db50();
          local_f0 = &local_c8;
          local_100 = (char *)CONCAT44(local_100._4_4_,*(undefined4 *)(param_1 + 0x104));
          local_108 = CONCAT44(local_108._4_4_,0x72);
          local_f8 = param_2;
          FUN_180015b40(uVar7,1,"[%s@%d] Module[%d] SetImage[%s] Value[%s]",
                        "CSingleModuleRst::SetValue");
        }
        uVar6 = FUN_1800f4570(local_e8,param_3,&local_c8);
        iVar5 = _Mtx_unlock(lVar3);
        if (iVar5 != 0) {
          std::_Throw_C_error(iVar5);
        }
      }
      if (local_e0 == (longlong *)0x0) {
        return uVar6;
      }
      LOCK();
      plVar1 = local_e0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) {
        return uVar6;
      }
      (**(code **)*local_e0)(local_e0);
      LOCK();
      piVar2 = (int *)((longlong)local_e0 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) {
        return uVar6;
      }
      (**(code **)(*local_e0 + 8))(local_e0);
      return uVar6;
    }
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar7 = FUN_18001db50();
      local_100 = (char *)CONCAT44(local_100._4_4_,*(undefined4 *)(param_1 + 0x104));
      local_108 = CONCAT44(local_108._4_4_,0x5e);
      local_f8 = param_2;
      FUN_180015b40(uVar7,4,"[%s@%d] Module[%d] set image[%s] with null shared memory name",
                    "CSingleModuleRst::SetValue");
    }
  }
  return 0xe0000001;
}

