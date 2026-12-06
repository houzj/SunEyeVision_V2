
void FUN_1801550a0(longlong param_1,longlong param_2,undefined8 *param_3)

{
  size_t _Size;
  longlong lVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  void *_Src;
  ulonglong uVar4;
  longlong local_98;
  longlong local_90;
  tm local_88;
  tm local_60;
  
  lVar1 = *(longlong *)(param_2 + 0x18) +
          SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(*(longlong *)(param_2 + 0x18)),8);
  lVar1 = (lVar1 >> 0x17) - (lVar1 >> 0x3f);
  if (lVar1 != *(longlong *)(param_1 + 0x70)) {
    if (*(int *)(param_1 + 0x48) == 0) {
      local_90 = lVar1;
      _localtime64_s(&local_88,&local_90);
    }
    else {
      local_98 = lVar1;
      _gmtime64_s(&local_60,&local_98);
      local_88.tm_sec = local_60.tm_sec;
      local_88.tm_min = local_60.tm_min;
      local_88.tm_hour = local_60.tm_hour;
      local_88.tm_mday = local_60.tm_mday;
      local_88.tm_mon = local_60.tm_mon;
      local_88.tm_year = local_60.tm_year;
      local_88.tm_wday = local_60.tm_wday;
      local_88.tm_yday = local_60.tm_yday;
      local_88.tm_isdst = local_60.tm_isdst;
    }
    *(int *)(param_1 + 0x4c) = local_88.tm_sec;
    *(int *)(param_1 + 0x50) = local_88.tm_min;
    *(int *)(param_1 + 0x54) = local_88.tm_hour;
    *(int *)(param_1 + 0x58) = local_88.tm_mday;
    *(int *)(param_1 + 0x5c) = local_88.tm_mon;
    *(int *)(param_1 + 0x60) = local_88.tm_year;
    *(int *)(param_1 + 100) = local_88.tm_wday;
    *(int *)(param_1 + 0x68) = local_88.tm_yday;
    *(int *)(param_1 + 0x6c) = local_88.tm_isdst;
    *(longlong *)(param_1 + 0x70) = lVar1;
  }
  puVar2 = *(undefined8 **)(param_1 + 0x78);
  uVar3 = 0;
  uVar4 = (ulonglong)((longlong)*(undefined8 **)(param_1 + 0x80) + (7 - (longlong)puVar2)) >> 3;
  if (*(undefined8 **)(param_1 + 0x80) < puVar2) {
    uVar4 = uVar3;
  }
  if (uVar4 != 0) {
    do {
      (**(code **)(*(longlong *)*puVar2 + 8))((longlong *)*puVar2,param_2,param_1 + 0x4c,param_3);
      uVar3 = uVar3 + 1;
      puVar2 = puVar2 + 1;
    } while (uVar3 != uVar4);
  }
  if (*(ulonglong *)(param_1 + 0x40) < 0x10) {
    _Src = (void *)(param_1 + 0x28);
  }
  else {
    _Src = *(void **)(param_1 + 0x28);
  }
  _Size = *(size_t *)(param_1 + 0x38);
  if (_Src != (void *)0x0) {
    uVar4 = param_3[2] + _Size;
    if ((ulonglong)param_3[3] < uVar4) {
      (**(code **)*param_3)(param_3,uVar4);
    }
    memmove((void *)(param_3[1] + param_3[2]),_Src,_Size);
    param_3[2] = uVar4;
  }
  return;
}

