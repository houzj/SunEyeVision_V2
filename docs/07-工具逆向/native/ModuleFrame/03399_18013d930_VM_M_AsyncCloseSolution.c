
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_AsyncCloseSolution(void)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined8 *local_60;
  longlong local_58 [3];
  longlong *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x13d930  22  VM_M_AsyncCloseSolution */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    local_68 = 0x492;
    FUN_180015b40(uVar2,2,"[%s@%d] VM_M_AsyncCloseSolution()","VM_M_AsyncCloseSolution");
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  local_40 = (longlong *)0x0;
  plVar3 = operator_new(0x20);
  if (plVar3 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *plVar3 = (longlong)
            std::
            _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(void)___ptr64,int,CControlDelegate>,CControlDelegate*___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
            ::vftable;
  plVar3[1] = (longlong)FUN_180047590;
  plVar3[2] = (longlong)&DAT_1802b22d0;
  local_40 = plVar3;
  if ((DAT_1802b3980 & 1) == 0) {
    DAT_1802b3980 = DAT_1802b3980 | 1;
    FUN_18015adb0();
    atexit(FUN_180202e30);
  }
  local_20 = 0;
  FUN_1800f3f70(local_38,local_58);
  FUN_1800fbd60(&DAT_1802b3998,local_38);
  if (local_40 != (longlong *)0x0) {
    (**(code **)(*local_40 + 0x20))
              (local_40,CONCAT71((int7)((ulonglong)local_58 >> 8),local_40 != local_58));
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    local_60 = (undefined8 *)FUN_18008f870(local_38,0);
    if (0xf < (ulonglong)local_60[3]) {
      local_60 = (undefined8 *)*local_60;
    }
    uVar2 = FUN_18001db50();
    local_68 = 0x498;
    FUN_180015b40(uVar2,2,"[%s@%d] return code: %s","VM_M_AsyncCloseSolution");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return 0;
}

