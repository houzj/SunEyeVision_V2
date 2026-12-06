
undefined8 FUN_1800a36a0(undefined8 param_1,int *param_2)

{
  if (param_2 == (int *)0x0) {
    return 0xe0000001;
  }
  memset(param_2,0,0x58484);
  sprintf_s((char *)(param_2 + 1),0x104,"%s");
  sprintf_s((char *)(param_2 + 0x42),0x400,"%d");
  *param_2 = *param_2 + 1;
  sprintf_s((char *)(param_2 + 0x162),0x104,"%s");
  sprintf_s((char *)(param_2 + 0x1a3),0x400,"%d");
  *param_2 = *param_2 + 1;
  sprintf_s((char *)(param_2 + 0x2c3),0x104,"%s");
  sprintf_s((char *)(param_2 + 0x304),0x400,"%d");
  *param_2 = *param_2 + 1;
  sprintf_s((char *)(param_2 + 0x424),0x104,"%s");
  sprintf_s((char *)(param_2 + 0x465),0x400,"%s");
  *param_2 = *param_2 + 1;
  sprintf_s((char *)(param_2 + 0x585),0x104,"%s");
  sprintf_s((char *)(param_2 + 0x5c6),0x400,"%s");
  *param_2 = *param_2 + 1;
  sprintf_s((char *)(param_2 + 0x6e6),0x104,"%s");
  sprintf_s((char *)(param_2 + 0x727),0x400,"%d");
  *param_2 = *param_2 + 1;
  return 0;
}

