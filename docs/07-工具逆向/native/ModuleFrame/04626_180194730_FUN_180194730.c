
undefined4 FUN_180194730(undefined4 param_1)

{
  undefined4 local_res8;
  
  local_res8._3_1_ = (undefined1)param_1;
  local_res8._0_3_ =
       CONCAT12((char)((uint)param_1 >> 8),
                CONCAT11((char)((uint)param_1 >> 0x10),(char)((uint)param_1 >> 0x18)));
  return local_res8;
}

