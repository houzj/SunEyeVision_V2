
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180015b40(longlong param_1,int param_2,char *param_3,undefined8 param_4)

{
  code *pcVar1;
  uint uVar2;
  undefined8 local_res20;
  undefined1 auStack_498 [32];
  undefined8 local_478;
  undefined4 uStack_470;
  undefined4 uStack_46c;
  undefined8 local_468;
  undefined4 local_458;
  undefined4 uStack_454;
  undefined4 uStack_450;
  undefined4 uStack_44c;
  undefined8 local_448;
  undefined8 local_438;
  char local_428 [1024];
  ulonglong local_28;
  
  local_438 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_498;
  if ((*(longlong *)(param_1 + 8) != 0) && (*(int *)(*(longlong *)(param_1 + 8) + 0x40) <= param_2))
  {
    local_res20 = param_4;
    uVar2 = _vsnprintf(local_428,0x3fe,param_3,(va_list)&local_res20);
    if (uVar2 < 0x3ff) {
      local_428[(int)uVar2] = '\n';
      if (0x3ff < (ulonglong)(longlong)(int)(uVar2 + 1)) {
        __report_rangecheckfailure();
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      local_428[(int)(uVar2 + 1)] = '\0';
    }
    else {
      local_428[0x3fe] = '\n';
      local_428[0x3ff] = '\0';
    }
    local_478 = 0;
    uStack_470 = 0;
    local_468 = 0;
    local_458 = 0;
    uStack_454 = 0;
    uStack_450 = 0;
    uStack_44c = uStack_46c;
    local_448 = 0;
    FUN_180015a00(*(undefined8 *)(param_1 + 8),&local_458,param_2,local_428);
  }
  return;
}

