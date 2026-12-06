
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801491b0(FILE *param_1)

{
  int _FileHandle;
  longlong lVar1;
  int *piVar2;
  undefined1 auStack_d8 [32];
  undefined8 local_b8;
  undefined1 *local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  undefined **local_88 [3];
  undefined1 local_70 [16];
  undefined8 local_60;
  undefined8 local_58;
  undefined **local_50 [3];
  undefined1 local_38 [16];
  undefined8 local_28;
  undefined8 local_20;
  ulonglong local_18;
  
  local_b8 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  if (param_1 == (FILE *)0x0) {
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    FUN_180006300(&local_a8,"Failed getting file size. fd is null",0x24);
    local_b0 = &local_a8;
    std::exception::exception((exception *)local_50);
    local_50[0] = spdlog::spdlog_ex::vftable;
    local_20 = 0xf;
    local_28 = 0;
    local_38[0] = 0;
    FUN_18001f540(local_38,&local_a8);
    if (0xf < local_90) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    std::exception::exception((exception *)local_88,(exception *)local_50);
    local_88[0] = spdlog::spdlog_ex::vftable;
    local_58 = 0xf;
    local_60 = 0;
    local_70[0] = 0;
    FUN_180006470(local_70,local_38,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_88,(ThrowInfo *)&DAT_1802a03d8);
  }
  _FileHandle = _fileno(param_1);
  lVar1 = _filelengthi64(_FileHandle);
  if (lVar1 < 0) {
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    FUN_180006300(&local_a8,"Failed getting file size from fd",0x20);
    piVar2 = _errno();
    FUN_180157f70(local_88,&local_a8,*piVar2);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_88,(ThrowInfo *)&DAT_1802a03d8);
  }
  return;
}

