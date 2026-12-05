
void FUN_1805fdd80(longlong *param_1,uint param_2)

{
  undefined1 *puVar1;
  byte bVar2;
  longlong lVar3;
  byte *pbVar4;
  longlong lVar5;
  
  lVar5 = *param_1;
  lVar3 = *(longlong *)(lVar5 + 0x20) - *(longlong *)(lVar5 + 0x18);
  if (param_2 < 0x80) {
    if (lVar3 < 1) {
      FUN_1805fbdb0(lVar5,1);
    }
  }
  else {
    if (param_2 < 0x800) {
      if (lVar3 < 1) {
        FUN_1805fbdb0(lVar5,1);
      }
      pbVar4 = *(byte **)(lVar5 + 0x18);
      *(byte **)(lVar5 + 0x18) = pbVar4 + 1;
      bVar2 = (byte)(param_2 >> 6) | 0xc0;
    }
    else {
      if (param_2 < 0x10000) {
        if (lVar3 < 1) {
          FUN_1805fbdb0(lVar5,1);
        }
        pbVar4 = *(byte **)(lVar5 + 0x18);
        *(byte **)(lVar5 + 0x18) = pbVar4 + 1;
        bVar2 = (byte)(param_2 >> 0xc) | 0xe0;
      }
      else {
        if (lVar3 < 1) {
          FUN_1805fbdb0(lVar5,1);
        }
        pbVar4 = *(byte **)(lVar5 + 0x18);
        *(byte **)(lVar5 + 0x18) = pbVar4 + 1;
        *pbVar4 = (byte)(param_2 >> 0x12) | 0xf0;
        *(int *)(param_1 + 1) = (int)param_1[1] + 1;
        lVar5 = *param_1;
        if (*(longlong *)(lVar5 + 0x20) - *(longlong *)(lVar5 + 0x18) < 1) {
          FUN_1805fbdb0(lVar5,1);
        }
        pbVar4 = *(byte **)(lVar5 + 0x18);
        *(byte **)(lVar5 + 0x18) = pbVar4 + 1;
        bVar2 = (byte)(param_2 >> 0xc) & 0x3f | 0x80;
      }
      *pbVar4 = bVar2;
      *(int *)(param_1 + 1) = (int)param_1[1] + 1;
      lVar5 = *param_1;
      if (*(longlong *)(lVar5 + 0x20) - *(longlong *)(lVar5 + 0x18) < 1) {
        FUN_1805fbdb0(lVar5,1);
      }
      pbVar4 = *(byte **)(lVar5 + 0x18);
      *(byte **)(lVar5 + 0x18) = pbVar4 + 1;
      bVar2 = (byte)(param_2 >> 6) & 0x3f | 0x80;
    }
    *pbVar4 = bVar2;
    *(int *)(param_1 + 1) = (int)param_1[1] + 1;
    lVar5 = *param_1;
    if (*(longlong *)(lVar5 + 0x20) - *(longlong *)(lVar5 + 0x18) < 1) {
      FUN_1805fbdb0(lVar5,1);
    }
    param_2 = (uint)((byte)param_2 & 0x3f | 0x80);
  }
  puVar1 = *(undefined1 **)(lVar5 + 0x18);
  *(undefined1 **)(lVar5 + 0x18) = puVar1 + 1;
  *puVar1 = (char)param_2;
  *(int *)(param_1 + 1) = (int)param_1[1] + 1;
  return;
}

