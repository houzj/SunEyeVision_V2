
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180157d00(undefined8 *param_1,int param_2,undefined8 *param_3)

{
  size_t _Size;
  char *_Src;
  errno_t eVar1;
  longlong lVar2;
  ulonglong uVar3;
  size_t _Size_00;
  undefined1 auStack_2b8 [32];
  int local_298;
  undefined8 *local_290;
  void *local_288;
  size_t sStack_280;
  undefined8 *local_278;
  undefined8 local_270;
  undefined **local_268;
  char *local_260;
  size_t local_258;
  ulonglong local_250;
  char local_248 [512];
  ulonglong local_48;
  
  local_270 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_2b8;
  local_268 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  local_260 = local_248;
  uVar3 = 500;
  local_250 = 500;
  _Size_00 = 0xffffffffffffffff;
  local_298 = param_2;
  local_290 = param_3;
  local_278 = param_1;
  do {
    _Src = local_260;
    local_258 = uVar3;
    eVar1 = strerror_s(local_260,uVar3,param_2);
    if (eVar1 == 0) {
      lVar2 = -1;
      do {
        lVar2 = lVar2 + 1;
      } while (_Src[lVar2] != '\0');
      if (lVar2 != uVar3 - 1) {
        local_288 = (void *)*param_3;
        _Size = param_3[1];
        lVar2 = param_1[2];
        uVar3 = _Size + lVar2;
        sStack_280 = _Size;
        if ((ulonglong)param_1[3] < uVar3) {
          (**(code **)*param_1)(param_1,uVar3);
        }
        param_1[2] = uVar3;
        memmove((void *)(param_1[1] + lVar2),local_288,_Size);
        lVar2 = param_1[2];
        uVar3 = lVar2 + 2;
        if ((ulonglong)param_1[3] < uVar3) {
          (**(code **)*param_1)(param_1,uVar3);
        }
        param_1[2] = uVar3;
        memmove((void *)(param_1[1] + lVar2),&DAT_18022ff24,2);
        if (*_Src == '\0') {
          _Size_00 = 0;
        }
        else {
          do {
            _Size_00 = _Size_00 + 1;
          } while (_Src[_Size_00] != '\0');
        }
        lVar2 = param_1[2];
        uVar3 = _Size_00 + lVar2;
        if ((ulonglong)param_1[3] < uVar3) {
          (**(code **)*param_1)(param_1,uVar3);
        }
        param_1[2] = uVar3;
        memmove((void *)(param_1[1] + lVar2),_Src,_Size_00);
        local_268 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
        if (local_260 != local_248) {
          operator_delete(local_260);
        }
        return;
      }
    }
    else if (eVar1 != 0x22) {
      local_268 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
      if (local_260 != local_248) {
        operator_delete(local_260);
      }
      local_288 = (void *)*param_3;
      sStack_280 = param_3[1];
      FUN_180157bb0(param_1,param_2,&local_288);
      return;
    }
    uVar3 = local_258 * 2;
    if (local_250 < uVar3) {
      (*(code *)*local_268)(&local_268,uVar3);
    }
  } while( true );
}

