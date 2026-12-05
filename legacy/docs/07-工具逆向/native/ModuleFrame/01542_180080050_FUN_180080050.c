
void FUN_180080050(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  longlong *plVar2;
  undefined8 uVar3;
  longlong local_50 [3];
  longlong *local_38;
  undefined1 local_30 [24];
  undefined8 local_18;
  
  uVar3 = 0xfffffffffffffffe;
  if (*(char *)(param_1 + 0x110) == '\0') {
    iVar1 = _Mtx_lock(param_1 + 0x20);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    if (*(char *)(param_1 + 0x110) == '\0') {
      *(undefined1 *)(param_1 + 0x110) = 1;
      local_38 = (longlong *)0x0;
      plVar2 = operator_new(0x20);
      if (plVar2 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      *plVar2 = (longlong)
                std::
                _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CDelayQueue::*)(void)___ptr64,int,CDelayQueue>,CDelayQueue*___ptr64_const>,0>,std::allocator<std::_Func_class<int>_>,int>
                ::vftable;
      plVar2[1] = (longlong)FUN_1800801a0;
      plVar2[2] = param_1;
      local_38 = plVar2;
      if ((DAT_1802b3980 & 1) == 0) {
        DAT_1802b3980 = DAT_1802b3980 | 1;
        FUN_18015adb0();
        atexit(FUN_180202e30);
      }
      local_18 = 0;
      FUN_1800f3f70(local_30,local_50,param_3,param_4,uVar3);
      FUN_1800fbd60(&DAT_1802b3998,local_30);
      if (local_38 != (longlong *)0x0) {
        (**(code **)(*local_38 + 0x20))
                  (local_38,CONCAT71((int7)((ulonglong)local_50 >> 8),local_38 != local_50));
      }
    }
    iVar1 = _Mtx_unlock(param_1 + 0x20);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
  }
  return;
}

