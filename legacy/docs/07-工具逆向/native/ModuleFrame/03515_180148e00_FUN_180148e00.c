
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180148e00(longlong param_1,undefined8 param_2)

{
  size_t sVar1;
  size_t sVar2;
  undefined8 uVar3;
  int *piVar4;
  undefined1 auStack_2d8 [32];
  undefined8 local_2b8;
  undefined1 local_2b0 [56];
  undefined1 local_278 [32];
  undefined1 local_258 [32];
  undefined **local_238;
  undefined1 *local_230;
  size_t local_228;
  undefined8 local_220;
  undefined1 local_218 [512];
  ulonglong local_18;
  
  local_2b8 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_2d8;
  local_228 = 0;
  local_238 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  local_230 = local_218;
  local_220 = 500;
  (**(code **)(**(longlong **)(param_1 + 0x10) + 8))
            (*(longlong **)(param_1 + 0x10),param_2,&local_238);
  *(longlong *)(param_1 + 0x50) = *(longlong *)(param_1 + 0x50) + local_228;
  if (*(ulonglong *)(param_1 + 0x40) < *(ulonglong *)(param_1 + 0x50)) {
    FUN_180151660(param_1);
    *(size_t *)(param_1 + 0x50) = local_228;
  }
  sVar1 = local_228;
  sVar2 = fwrite(local_230,1,local_228,*(FILE **)(param_1 + 0x60));
  if (sVar2 != sVar1) {
    uVar3 = FUN_180151220(local_258,param_1 + 0x68);
    uVar3 = FUN_180150750(local_278,"Failed writing to file ",uVar3);
    piVar4 = _errno();
    FUN_180157f70(local_2b0,uVar3,*piVar4);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_2b0,(ThrowInfo *)&DAT_1802a03d8);
  }
  local_238 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  if (local_230 != local_218) {
    operator_delete(local_230);
  }
  return;
}

