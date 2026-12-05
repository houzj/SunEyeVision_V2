// rea decompile_all
// name: FUN_180032010
// address: 0x180032010
// body: available
// range: 0x180032010-0x18003249e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180032010(longlong param_1,char *param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 *puVar4;
  longlong lVar5;
  longlong lVar6;
  undefined1 auStackY_128 [32];
  undefined2 local_e8 [2];
  undefined2 local_e4;
  undefined2 uStack_e2;
  undefined8 local_d8;
  code *local_d0;
  longlong local_c8;
  code *local_c0;
  code *local_b8;
  code *local_b0;
  undefined1 *local_a8;
  undefined4 local_a0;
  undefined1 local_9c;
  longlong local_98;
  undefined8 local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined8 local_78;
  undefined8 local_70;
  undefined4 local_68;
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_18005c000 ^ (ulonglong)auStackY_128;
  lVar6 = 2;
  cVar1 = FUN_180002bf0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_180002910();
    FUN_180002af0(uVar3,2,"[%s@%d] mq server work as [%d],this[%p,pAddr[%s]",
                  "CMQCommBaseServer::StartListen");
  }
  if (param_2 == (char *)0x0) {
    cVar1 = FUN_180002bf0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_180002910();
      FUN_180002af0(uVar3,4,"[%s@%d] bind socket input addr is null",
                    "CMQCommBaseServer::StartListen");
    }
  }
  else if ((*(longlong *)(param_1 + 0x70) == 0) || (*(int *)(param_1 + 0x78) == 0)) {
    cVar1 = FUN_180002bf0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_180002910();
      FUN_180002af0(uVar3,4,"[%s@%d] inter send buffer [%p] size is[%d]",
                    "CMQCommBaseServer::StartListen");
    }
    lVar6 = 10;
  }
  else {
    local_38 = 0xf;
    local_40 = 0;
    local_50 = 0;
    local_e8[0] = 0;
    lVar5 = 0;
    if (*param_2 != '\0') {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (param_2[lVar5] != '\0');
    }
    FUN_180006430(param_1 + 0x120,param_2,lVar5);
    cVar1 = FUN_180031260(param_2,&local_50,local_e8);
    if (cVar1 == '\0') {
      cVar1 = FUN_180002bf0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_180002910();
        FUN_180002af0(uVar3,4,"[%s@%d] bind socket input addr format error,addr[%s]",
                      "CMQCommBaseServer::StartListen");
      }
    }
    else {
      puVar4 = &local_50;
      if (0xf < local_38) {
        puVar4 = (undefined1 *)CONCAT71(uStack_4f,local_50);
      }
      lVar6 = FUN_18002c080(puVar4,local_e8[0]);
      *(longlong *)(param_1 + 0x18) = lVar6;
      if (lVar6 == -1) {
        cVar1 = FUN_180002bf0(4);
        if (cVar1 != '\0') {
          uVar3 = FUN_180002910();
          FUN_180002af0(uVar3,4,"[%s@%d] bind socket addr err[%s]","CMQCommBaseServer::StartListen")
          ;
        }
        lVar6 = 5;
      }
      else {
        if (*(longlong *)(param_1 + 0x1d8) != 0) {
          *(undefined4 *)(param_1 + 0x1e0) = 1;
          FUN_180039380();
          *(undefined8 *)(param_1 + 0x1d8) = 0;
        }
        *(undefined4 *)(param_1 + 0x1e0) = 0;
        lVar6 = FUN_180039200(FUN_180031a70,param_1,0x40000);
        *(longlong *)(param_1 + 0x1d8) = lVar6;
        if (lVar6 == 0) {
          cVar1 = FUN_180002bf0(4);
          if (cVar1 != '\0') {
            GetLastError();
            uVar3 = FUN_180002910();
            FUN_180002af0(uVar3,4,
                          "[%s@%d] create thread for asyn send data failed,err:%d, listen addr:%s",
                          "CMQCommBaseServer::StartListen");
          }
          lVar6 = 10;
        }
        else {
          *(undefined1 *)(param_1 + 0x1f8) = 0;
          cVar1 = FUN_180002bf0(2);
          if (cVar1 != '\0') {
            uVar3 = FUN_180002910();
            FUN_180002af0(uVar3,2,"[%s@%d] start server listen addr [%s:%d] succ!!!",
                          "CMQCommBaseServer::StartListen");
          }
          _local_e4 = CONCAT22(*(undefined2 *)(param_1 + 0x80),1);
          iVar2 = setsockopt(*(SOCKET *)(param_1 + 0x18),0xffff,0x80,(char *)&local_e4,4);
          if ((iVar2 != 0) && (cVar1 = FUN_180002bf0(3), cVar1 != '\0')) {
            GetLastError();
            uVar3 = FUN_180002910();
            FUN_180002af0(uVar3,3,"[%s@%d] Set linger on failed,sockethanle[%p],time[%d],error[%d]",
                          "CMQCommBaseServer::StartListen");
          }
          local_90 = 0;
          local_88 = 0;
          local_80 = 0;
          local_78 = 0;
          local_70 = 0;
          local_68 = 0;
          local_d8 = *(undefined8 *)(param_1 + 0x18);
          local_d0 = FUN_1800316e0;
          local_c0 = FUN_18002e110;
          local_a0 = *(undefined4 *)(param_1 + 0xe0);
          local_b8 = FUN_18002dad0;
          local_b0 = FUN_18002e5b0;
          local_a8 = &LAB_1800316d0;
          local_98 = param_1 + 0x1f0;
          local_9c = *(int *)(param_1 + 0x20) != 0;
          local_c8 = param_1;
          uVar3 = FUN_180033ef0();
          iVar2 = FUN_180037500(uVar3,&local_d8);
          if (iVar2 == 0) {
            LOCK();
            *(undefined4 *)(param_1 + 0x1e4) = 0;
            UNLOCK();
            lVar6 = 0;
          }
          else {
            lVar6 = 8;
          }
        }
      }
    }
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(uStack_4f,local_50));
    }
  }
  return lVar6;
}

