
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800dac60(undefined8 param_1)

{
  int iVar1;
  wchar_t *_Name;
  undefined4 extraout_var;
  ulonglong extraout_RAX;
  ulonglong uVar2;
  undefined1 auStack_88 [32];
  void *local_68 [3];
  ulonglong local_50;
  _stat64i32 local_48;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  _Name = (wchar_t *)FUN_1800daac0(local_68,param_1,DAT_1802a66c4 == 1);
  if (7 < *(ulonglong *)(_Name + 0xc)) {
    _Name = *(wchar_t **)_Name;
  }
  iVar1 = _wstat64i32(_Name,&local_48);
  uVar2 = CONCAT44(extraout_var,iVar1);
  if (7 < local_50) {
    operator_delete(local_68[0]);
    uVar2 = extraout_RAX;
  }
  if ((iVar1 == 0) && (uVar2 = 0x4000, (local_48.st_mode & 0x4000) != 0)) {
    uVar2 = 0x4001;
  }
  else {
    uVar2 = uVar2 & 0xffffffffffffff00;
  }
  return uVar2;
}

