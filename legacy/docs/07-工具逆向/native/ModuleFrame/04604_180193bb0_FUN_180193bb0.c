
undefined8 * FUN_180193bb0(undefined8 *param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  
  lpCriticalSection = operator_new(0x28);
  *param_1 = lpCriticalSection;
  InitializeCriticalSection(lpCriticalSection);
  return param_1;
}

