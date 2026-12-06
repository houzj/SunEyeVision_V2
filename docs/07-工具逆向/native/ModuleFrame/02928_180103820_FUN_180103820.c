
undefined8 FUN_180103820(longlong param_1,undefined8 param_2,char param_3,int *param_4)

{
  int iVar1;
  byte *pbVar2;
  char *pcVar3;
  undefined8 uVar4;
  char local_res8 [8];
  
  pbVar2 = (byte *)FUN_180102110(param_1 + 8);
  if ((pbVar2 != (byte *)0x0) && (*pbVar2 != 0)) {
    while ((((uint)(int)(char)*pbVar2 >> 7 & 1) == 0 && (iVar1 = isspace((uint)*pbVar2), iVar1 != 0)
           )) {
      if ((param_4 != (int *)0x0) && (*pbVar2 == 10)) {
        *param_4 = *param_4 + 1;
      }
      pbVar2 = pbVar2 + 1;
    }
    if (*pbVar2 == 0x3d) {
      pcVar3 = (char *)FUN_180101e10(pbVar2 + 1,param_4);
      local_res8[0] = *pcVar3;
      if ((local_res8[0] == '\"') || (local_res8[0] == '\'')) {
        local_res8[1] = 0;
        uVar4 = FUN_180102040(param_1 + 0x20,pcVar3 + 1,local_res8,(param_3 != '\0') + '\x02',
                              param_4);
        return uVar4;
      }
    }
  }
  return 0;
}

