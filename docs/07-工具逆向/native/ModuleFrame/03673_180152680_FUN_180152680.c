
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180152680(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 uVar3;
  longlong *plVar4;
  char cVar5;
  longlong lVar6;
  undefined1 auStack_1e8 [32];
  undefined8 local_1c8;
  undefined8 local_1c0;
  undefined8 uStack_1b8;
  undefined1 *local_1b0;
  undefined8 uStack_1a8;
  undefined8 local_1a0;
  undefined4 local_198;
  undefined4 uStack_194;
  undefined4 uStack_190;
  undefined4 uStack_18c;
  undefined4 local_188;
  undefined8 local_180;
  undefined8 local_178;
  undefined8 local_170;
  undefined8 local_168;
  undefined4 local_160;
  undefined4 uStack_15c;
  undefined4 uStack_158;
  undefined4 uStack_154;
  undefined8 local_150;
  undefined1 *local_148;
  undefined8 uStack_140;
  int local_138;
  undefined4 local_134;
  undefined8 local_130;
  undefined8 local_128;
  undefined **local_120;
  undefined1 *local_118;
  undefined8 local_110;
  undefined8 local_108;
  undefined1 local_100 [176];
  undefined8 local_50;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined8 local_40;
  longlong local_38;
  longlong *plStack_30;
  ulonglong local_28;
  
  local_1a0 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_1e8;
  local_1c8 = 10000;
  do {
    local_130 = 0;
    local_110 = 0;
    local_120 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
    local_118 = local_100;
    local_108 = 0xb0;
    local_50 = 0;
    uStack_48 = 0;
    local_40 = 0;
    local_38 = 0;
    plStack_30 = (longlong *)0x0;
    cVar5 = FUN_180152480(param_1,&local_138,local_1c8);
    plVar4 = plStack_30;
    if (cVar5 == '\0') {
      if (*(longlong *)(param_1 + 0x80) != 0) {
        if (*(longlong **)(param_1 + 0x80) == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
          std::_Xbad_function_call();
        }
        (**(code **)(**(longlong **)(param_1 + 0x80) + 0x10))();
      }
    }
    else if (local_138 == 0) {
      local_1b0 = local_118;
      uStack_1a8 = local_110;
      if (*(ulonglong *)(local_38 + 0x20) < 0x10) {
        lVar6 = local_38 + 8;
      }
      else {
        lVar6 = *(longlong *)(local_38 + 8);
      }
      uVar3 = *(undefined8 *)(local_38 + 0x18);
      local_1c0._0_4_ = (undefined4)lVar6;
      local_1c0._4_4_ = (undefined4)((ulonglong)lVar6 >> 0x20);
      uStack_1b8._0_4_ = (undefined4)uVar3;
      uStack_1b8._4_4_ = (undefined4)((ulonglong)uVar3 >> 0x20);
      local_198 = (undefined4)local_1c0;
      uStack_194 = local_1c0._4_4_;
      uStack_190 = (undefined4)uStack_1b8;
      uStack_18c = uStack_1b8._4_4_;
      local_188 = local_134;
      local_1c0 = lVar6;
      uStack_1b8 = uVar3;
      local_180 = _Xtime_get_ticks();
      GetCurrentThreadId();
      local_148 = local_1b0;
      uStack_140 = uStack_1a8;
      local_180 = local_130;
      local_178 = local_128;
      local_160 = (undefined4)local_50;
      uStack_15c = local_50._4_4_;
      uStack_158 = uStack_48;
      uStack_154 = uStack_44;
      local_150 = local_40;
      local_170 = 0;
      local_168 = 0;
      FUN_180152560(local_38,&local_198);
    }
    else if (local_138 == 1) {
      FUN_180152620(local_38);
    }
    else if (local_138 == 2) {
      if (plStack_30 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_30 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_30)(plStack_30);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      local_120 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
      if (local_118 != local_100) {
        operator_delete(local_118);
      }
      return;
    }
    plVar4 = plStack_30;
    if (plStack_30 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_30 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_30)(plStack_30);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    local_120 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
    if (local_118 != local_100) {
      operator_delete(local_118);
    }
  } while( true );
}

