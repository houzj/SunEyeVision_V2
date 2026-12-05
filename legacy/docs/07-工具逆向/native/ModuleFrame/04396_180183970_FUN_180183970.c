
longlong FUN_180183970(longlong *param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  char cVar3;
  longlong lVar4;
  undefined8 *local_res8;
  longlong local_res10;
  longlong local_res18;
  
  lVar1 = *param_1;
  local_res18 = lVar1;
  if (lVar1 != 0) {
    FUN_1801940b0(lVar1);
  }
  lVar4 = param_1[4];
  FUN_1800d0140(lVar4 + 0x58);
  local_res8 = *(undefined8 **)(lVar4 + 0x58);
  uVar2 = *(undefined8 *)(lVar4 + 0x68);
  *(undefined8 *)(lVar4 + 0x70) = uVar2;
  FUN_1800d0b40((undefined8 *)(lVar4 + 0x68),&local_res10,uVar2,0x10,&local_res8);
  *(undefined8 *)(lVar4 + 0x80) = 7;
  *(undefined8 *)(lVar4 + 0x88) = 8;
  lVar4 = param_1[4];
  FUN_1800d0140(lVar4 + 0x18);
  local_res8 = *(undefined8 **)(lVar4 + 0x18);
  uVar2 = *(undefined8 *)(lVar4 + 0x28);
  *(undefined8 *)(lVar4 + 0x30) = uVar2;
  FUN_1800d0b40((undefined8 *)(lVar4 + 0x28),&local_res10,uVar2,0x10,&local_res8);
  *(undefined8 *)(lVar4 + 0x40) = 7;
  *(undefined8 *)(lVar4 + 0x48) = 8;
  lVar4 = param_1[4];
  local_res8 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    local_res8 = (undefined8 *)*param_2;
  }
  FUN_180191ed0(lVar4 + 0x178,&local_res10,&local_res8);
  if (((local_res10 == *(longlong *)(lVar4 + 0x178)) ||
      (lVar4 = *(longlong *)(local_res10 + 0x18), lVar4 == 0)) &&
     ((param_1[3] == 0 || (lVar4 = FUN_180183970(param_1[3],param_2), lVar4 == 0)))) {
    cVar3 = FUN_18018a390(param_1,param_2);
    if (cVar3 != '\0') {
      lVar4 = param_1[4];
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      local_res8 = param_2;
      FUN_180191ed0(lVar4 + 0x178,&local_res10,&local_res8);
      if ((local_res10 != *(longlong *)(lVar4 + 0x178)) &&
         (lVar4 = *(longlong *)(local_res10 + 0x18), lVar4 != 0)) goto LAB_180183aed;
    }
    lVar4 = 0;
  }
LAB_180183aed:
  if (lVar1 != 0) {
    FUN_1801941b0(lVar1);
  }
  return lVar4;
}

