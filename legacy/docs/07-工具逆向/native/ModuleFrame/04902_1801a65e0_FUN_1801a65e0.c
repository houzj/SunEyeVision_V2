
undefined1 * FUN_1801a65e0(undefined1 *param_1,int param_2,longlong param_3,int *param_4)

{
  byte bVar1;
  byte *pbVar2;
  int iVar3;
  int iVar4;
  
  iVar4 = 0;
  pbVar2 = (byte *)(param_3 + 2);
  iVar3 = param_2 + -0x80 + (uint)*(byte *)(param_3 + 1) * 0x80;
  if ((char)*(byte *)(param_3 + 1) < '\0') {
    bVar1 = *pbVar2;
    pbVar2 = (byte *)(param_3 + 3);
    iVar3 = iVar3 + -0x4000 + (uint)bVar1 * 0x4000;
    if ((char)bVar1 < '\0') {
      bVar1 = *pbVar2;
      pbVar2 = (byte *)(param_3 + 4);
      iVar3 = iVar3 + (bVar1 + 0x7ff) * 0x200000;
      if ((char)bVar1 < '\0') {
        bVar1 = *pbVar2;
        pbVar2 = (byte *)(param_3 + 5);
        iVar3 = iVar3 + (bVar1 + 0xf) * 0x10000000;
        if ((char)bVar1 < '\0') {
          while (bVar1 = *pbVar2, pbVar2 = pbVar2 + 1, (char)bVar1 < '\0') {
            iVar4 = iVar4 + 1;
            if (4 < iVar4) {
              *param_1 = 0;
              *(byte **)(param_1 + 8) = pbVar2;
              return param_1;
            }
          }
        }
      }
    }
  }
  *param_4 = iVar3;
  *param_1 = 1;
  *(byte **)(param_1 + 8) = pbVar2;
  return param_1;
}

