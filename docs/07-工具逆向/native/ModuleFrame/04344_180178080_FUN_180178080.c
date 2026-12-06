
bool FUN_180178080(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  int iVar2;
  longlong *plVar3;
  longlong local_res10;
  longlong local_res18 [2];
  undefined **local_30;
  code *local_28;
  undefined1 local_20;
  
  if (DAT_1802b1578 != 2) {
    local_30 = google::protobuf::internal::FunctionClosure0::vftable;
    local_28 = FUN_1801850e0;
    local_20 = 0;
    FUN_18016e380(&DAT_1802b1578,&local_30,param_3,param_4,0xfffffffffffffffe);
    FUN_180193c30(&local_30);
  }
  plVar3 = DAT_1802b1570;
  lVar1 = *DAT_1802b1570;
  local_res10 = FUN_1800202d0(DAT_1802b1570,param_1);
  if (local_res10 != *plVar3) {
    iVar2 = FUN_180020a60(param_1,local_res10 + 0x20);
    if (-1 < iVar2) {
      plVar3 = &local_res10;
      goto LAB_180178125;
    }
  }
  local_res18[0] = *plVar3;
  plVar3 = local_res18;
LAB_180178125:
  return *plVar3 != lVar1;
}

