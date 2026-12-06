
longlong FUN_1801835b0(longlong *param_1,undefined8 param_2,undefined4 param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  char cVar3;
  longlong lVar4;
  undefined8 local_res8;
  undefined8 local_res10;
  undefined1 local_20 [8];
  
  lVar1 = *param_1;
  local_res10 = param_2;
  if (lVar1 != 0) {
    FUN_1801940b0(lVar1);
  }
  lVar4 = param_1[4];
  FUN_1800d0140(lVar4 + 0x58);
  local_res8 = *(undefined8 *)(lVar4 + 0x58);
  uVar2 = *(undefined8 *)(lVar4 + 0x68);
  *(undefined8 *)(lVar4 + 0x70) = uVar2;
  FUN_1800d0b40((undefined8 *)(lVar4 + 0x68),local_20,uVar2,0x10,&local_res8);
  *(undefined8 *)(lVar4 + 0x80) = 7;
  *(undefined8 *)(lVar4 + 0x88) = 8;
  lVar4 = param_1[4];
  FUN_1800d0140(lVar4 + 0x18);
  local_res8 = *(undefined8 *)(lVar4 + 0x18);
  uVar2 = *(undefined8 *)(lVar4 + 0x28);
  *(undefined8 *)(lVar4 + 0x30) = uVar2;
  FUN_1800d0b40((undefined8 *)(lVar4 + 0x28),local_20,uVar2,0x10,&local_res8);
  *(undefined8 *)(lVar4 + 0x40) = 7;
  *(undefined8 *)(lVar4 + 0x48) = 8;
  lVar4 = FUN_1801834f0(param_1[4],local_res10,param_3);
  if (lVar4 == 0) {
    if (param_1[3] != 0) {
      lVar4 = FUN_1801835b0(param_1[3],local_res10,param_3);
      if (lVar4 != 0) goto LAB_1801836e9;
    }
    uVar2 = local_res10;
    cVar3 = FUN_18018a2a0(param_1,local_res10,param_3);
    if (cVar3 != '\0') {
      lVar4 = FUN_1801834f0(param_1[4],uVar2,param_3);
      if (lVar4 != 0) goto LAB_1801836e9;
    }
    lVar4 = 0;
  }
LAB_1801836e9:
  if (lVar1 != 0) {
    FUN_1801941b0(lVar1);
  }
  return lVar4;
}

