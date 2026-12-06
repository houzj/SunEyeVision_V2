
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_1800bdb50(longlong param_1,int param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  undefined8 **ppuVar7;
  longlong *plVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  rsize_t _MaxCount;
  undefined1 auStack_288 [32];
  undefined8 *local_268;
  int local_260;
  undefined8 *local_258;
  int local_248 [2];
  longlong local_240;
  longlong local_238;
  longlong local_230;
  undefined8 *local_228;
  undefined8 *local_220;
  undefined8 local_218;
  undefined8 uStack_210;
  undefined8 local_208;
  int *local_200;
  longlong *local_1f8;
  int local_1e8;
  undefined1 local_1e4 [204];
  int local_118;
  undefined1 local_114 [204];
  ulonglong local_48;
  
  local_208 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_288;
  local_240 = param_1 + 8;
  local_248[0] = param_2;
  iVar5 = _Mtx_lock();
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  puVar13 = *(undefined8 **)(param_1 + 0x10);
  cVar4 = *(char *)((longlong)puVar13[1] + 0x19);
  puVar3 = puVar13;
  puVar12 = (undefined8 *)puVar13[1];
  while (cVar4 == '\0') {
    if (*(int *)(puVar12 + 4) < local_248[0]) {
      puVar11 = (undefined8 *)puVar12[2];
      puVar12 = puVar3;
    }
    else {
      puVar11 = (undefined8 *)*puVar12;
    }
    puVar3 = puVar12;
    puVar12 = puVar11;
    cVar4 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puVar3 == puVar13) || (local_248[0] < *(int *)(puVar3 + 4))) {
    local_228 = puVar13;
    ppuVar7 = &local_228;
  }
  else {
    local_220 = puVar3;
    ppuVar7 = &local_220;
  }
  if (*ppuVar7 == puVar13) {
    uVar6 = 0xe0000302;
  }
  else {
    plVar8 = (longlong *)FUN_18007daa0(param_1 + 0x10,local_248);
    lVar9 = FUN_1800202d0(plVar8,param_3);
    if ((lVar9 == *plVar8) || (iVar5 = FUN_180020a60(param_3,lVar9 + 0x20), iVar5 < 0)) {
      local_238 = *plVar8;
      plVar8 = &local_238;
    }
    else {
      local_230 = lVar9;
      plVar8 = &local_230;
    }
    lVar9 = *plVar8;
    plVar8 = (longlong *)FUN_18007daa0(param_1 + 0x10);
    if (lVar9 == *plVar8) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        uVar10 = FUN_18001db50();
        local_260 = local_248[0];
        local_268 = (undefined8 *)CONCAT44(local_268._4_4_,0x7d);
        local_258 = param_3;
        FUN_180015b40(uVar10,4,"[%s@%d] Variable not found, module id=%d, param name=%s",
                      "CModuleParamBindingMgr::DelModuleParamBinding");
      }
      uVar6 = 0xe0000001;
    }
    else {
      plVar8 = *(longlong **)(lVar9 + 0x50);
      piVar2 = *(int **)(lVar9 + 0x48);
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar8 + 1) = (int)plVar8[1] + 1;
        UNLOCK();
      }
      local_200 = piVar2;
      local_1f8 = plVar8;
      if ((piVar2 != (int *)0x0) && (*piVar2 == 3)) {
        memset(local_114,0,0xc0);
        local_118 = local_248[0];
        puVar13 = param_3;
        if (0xf < (ulonglong)param_3[3]) {
          puVar13 = (undefined8 *)*param_3;
        }
        memcpy_s(local_114,0x80,puVar13,param_3[2]);
        local_1e8 = 0;
        memset(local_1e4,0,0xc0);
        local_1e8 = piVar2[0x23];
        _MaxCount = 0xffffffffffffffff;
        do {
          _MaxCount = _MaxCount + 1;
        } while (*(char *)((longlong)(piVar2 + 0x24) + _MaxCount) != '\0');
        memcpy_s(local_1e4,0x80,piVar2 + 0x24,_MaxCount);
        FUN_1800c1760(param_1,&local_1e8,&local_118);
      }
      local_218 = 0;
      uStack_210 = 0;
      uVar10 = *(undefined8 *)(lVar9 + 0x48);
      if (*(longlong *)(lVar9 + 0x50) != 0) {
        LOCK();
        piVar2 = (int *)(*(longlong *)(lVar9 + 0x50) + 8);
        *piVar2 = *piVar2 + 1;
        UNLOCK();
      }
      FUN_180015c40(&local_218,uVar10);
      local_268 = &local_218;
      uVar6 = FUN_1800be8e0(param_1,local_248[0],param_3,*(undefined4 *)(lVar9 + 0x40));
      uVar10 = FUN_18007daa0(param_1 + 0x10,local_248);
      FUN_18007dcd0(uVar10,param_3);
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
    }
  }
  iVar5 = _Mtx_unlock(local_240);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return uVar6;
}

