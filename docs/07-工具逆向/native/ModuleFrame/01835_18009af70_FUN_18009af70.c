
void FUN_18009af70(char *param_1,size_t param_2,char *param_3,undefined8 param_4)

{
  undefined8 local_res20;
  
  local_res20 = param_4;
  _vsnprintf_s(param_1,0x80,param_2,param_3,(va_list)&local_res20);
  return;
}

