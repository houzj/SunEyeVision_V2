
undefined8 FUN_180700930(byte *param_1,int *param_2)

{
  byte *pbVar1;
  undefined8 uVar2;
  int iVar3;
  int iVar4;
  byte *pbVar5;
  
  iVar3 = 0;
  pbVar5 = param_1;
  if (0xf < *(ulonglong *)(param_1 + 0x18)) {
    pbVar5 = *(byte **)param_1;
  }
  pbVar1 = pbVar5 + *(longlong *)(param_1 + 0x10);
  do {
    if (pbVar1 <= pbVar5) {
      *param_2 = iVar3;
      if (0xf < *(ulonglong *)(param_1 + 0x18)) {
        func_0x000180745cac(*(undefined8 *)param_1);
      }
      uVar2 = 1;
code_r0x0001807009a6:
      param_1[0x18] = 0xf;
      param_1[0x19] = 0;
      param_1[0x1a] = 0;
      param_1[0x1b] = 0;
      param_1[0x1c] = 0;
      param_1[0x1d] = 0;
      param_1[0x1e] = 0;
      param_1[0x1f] = 0;
      param_1[0x10] = 0;
      param_1[0x11] = 0;
      param_1[0x12] = 0;
      param_1[0x13] = 0;
      param_1[0x14] = 0;
      param_1[0x15] = 0;
      param_1[0x16] = 0;
      param_1[0x17] = 0;
      *param_1 = 0;
      return uVar2;
    }
    iVar4 = *pbVar5 - 0x30;
    if ((9 < iVar4) || (iVar4 < 0)) {
      *param_2 = iVar3;
code_r0x0001807009c7:
      if (0xf < *(ulonglong *)(param_1 + 0x18)) {
        func_0x000180745cac(*(undefined8 *)param_1);
      }
      uVar2 = 0;
      goto code_r0x0001807009a6;
    }
    if (0xccccccc < iVar3) {
code_r0x0001807009c0:
      *param_2 = 0x7fffffff;
      goto code_r0x0001807009c7;
    }
    if (0x7fffffff - iVar4 < iVar3 * 10) goto code_r0x0001807009c0;
    pbVar5 = pbVar5 + 1;
    iVar3 = iVar3 * 10 + iVar4;
  } while( true );
}

