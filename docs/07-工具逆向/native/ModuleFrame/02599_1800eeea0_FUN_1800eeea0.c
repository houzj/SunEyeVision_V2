
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800eeea0(longlong param_1,int param_2,char *param_3,int param_4,undefined8 param_5,
                       undefined8 *param_6,undefined4 *param_7,longlong param_8)

{
  longlong *plVar1;
  int *piVar2;
  code *pcVar3;
  char cVar4;
  int iVar5;
  uint uVar6;
  undefined8 uVar7;
  longlong *plVar8;
  longlong lVar9;
  ulonglong uVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 auStack_e8 [32];
  longlong local_c8;
  int local_c0;
  undefined4 local_b8;
  undefined8 local_b0;
  int local_a8 [2];
  int local_a0 [2];
  longlong local_98;
  undefined4 local_90 [2];
  undefined8 local_88;
  longlong *local_80;
  undefined8 local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_78 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  if ((((param_2 == -1) || (param_4 == -1)) || (param_3 == (char *)0x0)) ||
     ((param_7 == (undefined4 *)0x0 || (param_8 == 0)))) {
    uVar10 = 0xe0000001;
  }
  else {
    lVar11 = param_1 + 0x188;
    local_a8[0] = param_4;
    local_a0[0] = param_2;
    local_98 = lVar11;
    iVar5 = _Mtx_lock(lVar11);
    if (iVar5 != 0) {
      std::_Throw_C_error(iVar5);
    }
    local_58 = 0xf;
    local_60 = 0;
    local_70 = 0;
    if (*param_3 == '\0') {
      lVar12 = 0;
    }
    else {
      lVar12 = -1;
      do {
        lVar12 = lVar12 + 1;
      } while (param_3[lVar12] != '\0');
    }
    FUN_180006300(&local_70,param_3,lVar12);
    uVar7 = FUN_1800f07b0(param_1 + 8,local_a0);
    FUN_1800f0f30(uVar7,&local_70);
    if (0xf < local_58) {
      operator_delete((void *)CONCAT71(uStack_6f,local_70));
    }
    local_58 = 0xf;
    local_60 = 0;
    local_70 = 0;
    FUN_1800ee860(local_90);
    local_c8 = param_8;
    uVar6 = FUN_1800ef110();
    uVar10 = (ulonglong)uVar6;
    if (uVar6 == 0) {
      plVar8 = (longlong *)FUN_1800f0970(param_1 + 0x48,local_a8);
      lVar12 = *plVar8;
      lVar9 = FUN_18001f260();
      if (plVar8[1] == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        pcVar3 = (code *)swi(3);
        uVar10 = (*pcVar3)();
        return uVar10;
      }
      plVar8[1] = plVar8[1] + 1;
      *(longlong *)(lVar12 + 8) = lVar9;
      **(longlong **)(lVar9 + 8) = lVar9;
      *param_6 = local_88;
      *param_7 = local_90[0];
      cVar4 = FUN_18001dbc0(0);
      if (cVar4 != '\0') {
        uVar7 = FUN_18001db50();
        local_b0 = *param_6;
        local_b8 = *param_7;
        local_c0 = local_a8[0];
        local_c8 = CONCAT44(local_c8._4_4_,0x4b);
        FUN_180015b40(uVar7,0,"[%s@%d] Procedure %d get pointset %d_%p",
                      "CSafePointerResultCache::GetPointset");
      }
    }
    plVar8 = local_80;
    if (local_80 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_80 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      lVar11 = local_98;
      if ((int)*plVar1 == 0) {
        (**(code **)*local_80)(local_80);
        LOCK();
        piVar2 = (int *)((longlong)plVar8 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        lVar11 = local_98;
        if (*piVar2 == 0) {
          (**(code **)(*local_80 + 8))();
          lVar11 = local_98;
        }
      }
    }
    iVar5 = _Mtx_unlock(lVar11);
    if (iVar5 != 0) {
      std::_Throw_C_error(iVar5);
    }
  }
  return uVar10;
}

