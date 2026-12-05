
longlong FUN_180071590(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  *(undefined8 *)(param_1 + 0x18) = 0;
  puVar1 = operator_new(0x78);
  if (puVar1 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *puVar1 = std::
            _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(std::shared_ptr<CLoopNode>&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_const&___ptr64,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,std::atomic<int>*___ptr64,int,int&___ptr64,bool,CControlDelegate::eImportExportType)___ptr64,int,CControlDelegate,std::shared_ptr<class_CLoopNode>&___ptr64,std::basic_string<wchar_t,struct_std::char_traits<wchar_t>,class_std::allocator<wchar_t>_>_const&___ptr64,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,std::atomic<int>*___ptr64,int,int&___ptr64,bool,CControlDelegate::eImportExportType>,CControlDelegate*___ptr64_const,std::shared_ptr<CLoopNode>&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,std::atomic<int>*___ptr64,int&___ptr64,int&___ptr64,bool&___ptr64,CControlDelegate::eImportExportType>,0>,std::allocator<std::_Func_class<int>_>,int>
            ::vftable;
  puVar1[1] = *param_2;
  FUN_180076b70(puVar1 + 2,param_2 + 1,param_3,param_4,uVar2);
  puVar1[0xd] = param_2[0xc];
  *(undefined8 **)(param_1 + 0x18) = puVar1;
  return param_1;
}

