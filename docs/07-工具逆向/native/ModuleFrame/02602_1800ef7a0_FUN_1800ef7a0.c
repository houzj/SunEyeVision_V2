
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1800ef7a0(longlong param_1,int param_2,char *param_3,int param_4,int param_5,
                      longlong *param_6,undefined8 *param_7,int *param_8,char *param_9,
                      ulonglong param_10)

{
  int *piVar1;
  code *pcVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  ulonglong uVar11;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  int local_d0;
  undefined8 local_c8;
  longlong local_c0;
  char *local_b8;
  int local_a8 [2];
  int local_a0 [2];
  longlong local_98;
  longlong *plStack_90;
  longlong local_88;
  longlong local_80;
  undefined8 local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_78 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  if ((((param_2 == -1) || (param_4 == -1)) || (param_3 == (char *)0x0)) ||
     ((param_7 == (undefined8 *)0x0 || (param_8 == (int *)0x0)))) {
    lVar9 = 0xe0000001;
  }
  else {
    local_80 = param_1 + 400;
    local_a8[0] = param_4;
    local_a0[0] = param_2;
    local_88 = param_1;
    iVar4 = _Mtx_lock();
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    local_58 = 0xf;
    lVar9 = 0;
    local_60 = 0;
    local_70 = 0;
    lVar10 = lVar9;
    if (*param_3 != '\0') {
      lVar10 = -1;
      do {
        lVar10 = lVar10 + 1;
      } while (param_3[lVar10] != '\0');
    }
    FUN_180006300(&local_70,param_3,lVar10);
    uVar5 = FUN_1800f0b30(local_88 + 0x88,local_a0);
    plVar6 = (longlong *)FUN_1800f10a0(uVar5,&local_70);
    if (0xf < local_58) {
      operator_delete((void *)CONCAT71(uStack_6f,local_70));
    }
    local_58 = 0xf;
    local_60 = 0;
    local_70 = 0;
    local_98 = 0;
    plStack_90 = (longlong *)0x0;
    iVar4 = (int)(plVar6[1] - *plVar6 >> 4);
    *param_8 = iVar4;
    lVar10 = *plVar6;
    uVar11 = (ulonglong)param_5;
    if (uVar11 < (ulonglong)(plVar6[1] - lVar10 >> 4)) {
      plVar6 = *(longlong **)(lVar10 + 8 + uVar11 * 0x10);
      local_98 = *(longlong *)(lVar10 + uVar11 * 0x10);
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar6 + 1) = (int)plVar6[1] + 1;
        UNLOCK();
      }
      plStack_90 = plVar6;
      if (local_98 != 0) {
        lVar10 = lVar9;
        if (*(longlong *)(local_98 + 0x30) != 0) {
          lVar10 = *(longlong *)(local_98 + 0x30) + 0x80;
        }
        *param_6 = lVar10;
        *param_7 = *(undefined8 *)(local_98 + 0x38);
        if ((param_9 == (char *)0x0) || (param_10 <= *(ulonglong *)(local_98 + 0x10))) {
          cVar3 = FUN_18001dbc0(0);
          if (cVar3 != '\0') {
            uVar5 = FUN_18001db50();
            local_c8 = *param_7;
            local_d0 = local_a8[0];
            local_d8 = 0xab;
            FUN_180015b40(uVar5,0,"[%s@%d] Procedure %d get image %d_%p",
                          "CSafePointerResultCache::GetImage");
          }
        }
        else {
          sprintf_s(param_9,param_10,"%s");
          cVar3 = FUN_18001dbc0(0);
          if (cVar3 != '\0') {
            uVar5 = FUN_18001db50();
            local_b8 = param_9;
            local_c0 = *param_6;
            local_c8 = *param_7;
            local_d0 = local_a8[0];
            local_d8 = 0xa7;
            FUN_180015b40(uVar5,0,"[%s@%d] Procedure %d get image %d_%p_%s",
                          "CSafePointerResultCache::GetImage");
          }
        }
        plVar7 = (longlong *)FUN_1800f0970(local_88 + 200,local_a8);
        lVar10 = *plVar7;
        lVar8 = FUN_18001f260(extraout_XMM0_Da,lVar10,*(undefined8 *)(lVar10 + 8),&local_98);
        if (plVar7[1] == 0x7fffffffffffffe) {
          std::_Xlength_error("list<T> too long");
          pcVar2 = (code *)swi(3);
          lVar9 = (*pcVar2)();
          return lVar9;
        }
        plVar7[1] = plVar7[1] + 1;
        *(longlong *)(lVar10 + 8) = lVar8;
        **(longlong **)(lVar8 + 8) = lVar8;
      }
    }
    else {
      lVar9 = 0xe0000014;
      if (iVar4 == 0) {
        lVar9 = 0xe0000314;
      }
      plVar6 = (longlong *)0x0;
    }
    plVar7 = plStack_90;
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar6 = plVar6 + 1;
      *(int *)plVar6 = (int)*plVar6 + -1;
      UNLOCK();
      if ((int)*plVar6 == 0) {
        (**(code **)*plStack_90)(plStack_90);
        LOCK();
        piVar1 = (int *)((longlong)plVar7 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_90 + 8))();
        }
      }
    }
    iVar4 = _Mtx_unlock(local_80);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
  }
  return lVar9;
}

