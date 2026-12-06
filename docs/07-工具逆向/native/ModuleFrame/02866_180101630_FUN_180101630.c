
longlong FUN_180101630(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  *(undefined8 *)(param_1 + 0x18) = 0;
  puVar3 = operator_new(0x38);
  if (puVar3 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *puVar3 = std::
            _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CWorkFlow::*)(std::shared_ptr<CAbstractModuleNode>,eRunFlag)___ptr64,int,CWorkFlow,std::shared_ptr<class_CAbstractModuleNode>,eRunFlag>,CWorkFlow*___ptr64_const,std::shared_ptr<CAbstractModuleNode>&___ptr64,eRunFlag&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
            ::vftable;
  puVar3[1] = *param_2;
  *(undefined4 *)(puVar3 + 2) = *(undefined4 *)(param_2 + 1);
  puVar3[3] = 0;
  puVar3[4] = 0;
  lVar1 = param_2[3];
  uVar2 = param_2[2];
  if (lVar1 != 0) {
    LOCK();
    *(int *)(lVar1 + 8) = *(int *)(lVar1 + 8) + 1;
    UNLOCK();
  }
  FUN_180015c40(puVar3 + 3,uVar2,lVar1,param_4,uVar4);
  puVar3[5] = param_2[4];
  *(undefined8 **)(param_1 + 0x18) = puVar3;
  return param_1;
}

