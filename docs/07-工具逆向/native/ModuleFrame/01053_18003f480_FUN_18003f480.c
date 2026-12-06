
ulonglong FUN_18003f480(char *param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  int iVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined8 *local_res10;
  undefined8 local_40;
  undefined8 uStack_38;
  undefined4 local_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  
  local_res10 = param_2;
  if (*param_1 == '\0') {
    uVar3 = 1;
    FUN_1801e3930(&local_res10);
    FUN_1801e3990(&local_res10,0);
    iVar2 = FUN_1801e3f50(param_1 + 8,&local_res10,FUN_1800fcc70,param_3);
    FUN_1801e38e0(&local_res10);
    if (iVar2 == 0) {
      *param_1 = '\x01';
      local_res10 = &local_40;
      puVar5 = operator_new(0x30);
      if (puVar5 == (undefined8 *)0x0) {
        puVar5 = (undefined8 *)0x0;
      }
      else {
        *puVar5 = 0;
        puVar5[1] = 0;
        uVar4 = FUN_18003c820();
        *puVar5 = uVar4;
        *(undefined4 *)(puVar5 + 2) = 1;
        iVar2 = _Mtx_init(puVar5 + 3,2);
        if (iVar2 != 0) {
          std::_Throw_C_error(iVar2);
        }
        puVar5[4] = 0;
        puVar5[5] = 0;
        uVar4 = FUN_1800b1920();
        puVar5[4] = uVar4;
      }
      local_40 = 0;
      uStack_38 = 0;
      FUN_18003fb40(&local_40,puVar5);
      local_28 = *(undefined4 *)(param_1 + 8);
      uStack_24 = *(undefined4 *)(param_1 + 0xc);
      uStack_20 = *(undefined4 *)(param_1 + 0x10);
      uStack_1c = *(undefined4 *)(param_1 + 0x14);
      lVar6 = FUN_1801e4340(&local_28);
      if (lVar6 == 0) {
        lVar6 = *(longlong *)(param_1 + 0x18);
      }
      else {
        *(longlong *)(param_1 + 0x18) = lVar6;
      }
      uVar4 = FUN_18008ecc0();
      FUN_1800b47f0(uVar4,lVar6,&local_40);
    }
    else {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,"[%s@%d] Create thread failed, return code: %d",
                      "CConcurrentWorkThread::Start",0x36,iVar2);
      }
      uVar3 = 0;
    }
  }
  else {
    uVar3 = FUN_18001dbc0(2);
    if ((char)uVar3 != '\0') {
      uVar4 = FUN_18001db50();
      uVar3 = FUN_180015b40(uVar4,2,"[%s@%d] create thread failed: already started",
                            "CConcurrentWorkThread::Start",0x2f);
    }
    uVar3 = uVar3 & 0xffffffffffffff00;
  }
  return uVar3;
}

