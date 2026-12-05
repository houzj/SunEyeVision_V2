
undefined8 *
FUN_180075cf0(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  if ((param_2 == (undefined8 *)0x0) && (param_2 = operator_new(0x78), param_2 == (undefined8 *)0x0)
     ) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  if (param_2 != (undefined8 *)0x0) {
    *param_2 = std::
               _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(std::shared_ptr<CLoopNode>&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_const&___ptr64,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,std::atomic<int>*___ptr64,int,int&___ptr64,bool,CControlDelegate::eImportExportType)___ptr64,int,CControlDelegate,std::shared_ptr<class_CLoopNode>&___ptr64,std::basic_string<wchar_t,struct_std::char_traits<wchar_t>,class_std::allocator<wchar_t>_>_const&___ptr64,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,std::atomic<int>*___ptr64,int,int&___ptr64,bool,CControlDelegate::eImportExportType>,CControlDelegate*___ptr64_const,std::shared_ptr<CLoopNode>&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,std::atomic<int>*___ptr64,int&___ptr64,int&___ptr64,bool&___ptr64,CControlDelegate::eImportExportType>,0>,std::allocator<std::_Func_class<int>_>,int>
               ::vftable;
    param_2[1] = *(undefined8 *)(param_1 + 8);
    FUN_180076b70(param_2 + 2,param_1 + 0x10,param_3,param_4,uVar1);
    param_2[0xd] = *(undefined8 *)(param_1 + 0x68);
  }
  return param_2;
}

