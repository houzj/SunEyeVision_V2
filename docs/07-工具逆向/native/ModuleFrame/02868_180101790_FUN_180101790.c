
longlong FUN_180101790(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  *(undefined8 *)(param_1 + 0x18) = 0;
  puVar1 = operator_new(0x50);
  if (puVar1 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *puVar1 = std::
            _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CWorkFlow::*)(std::shared_ptr<CAbstractModuleNode>,std::function<int___cdecl(void)>)___ptr64,int,CWorkFlow,std::shared_ptr<class_CAbstractModuleNode>,std::function<int___cdecl(void)>_>,CWorkFlow*___ptr64_const,std::shared_ptr<CModuleNode>&___ptr64,std::function<int___cdecl(void)>&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
            ::vftable;
  puVar1[1] = *param_2;
  FUN_180101ac0(puVar1 + 2,param_2 + 1,param_3,param_4,uVar2);
  puVar1[8] = param_2[7];
  *(undefined8 **)(param_1 + 0x18) = puVar1;
  return param_1;
}

