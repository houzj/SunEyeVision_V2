// rea decompile_all
// name: FUN_180037900
// address: 0x180037900
// body: available
// range: 0x180037900-0x180037d9e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180037900(undefined8 param_1,undefined8 *param_2)

{
  undefined4 uVar1;
  char cVar2;
  u_short uVar3;
  u_short uVar4;
  int iVar5;
  undefined8 uVar6;
  SOCKET s;
  longlong lVar7;
  undefined8 *puVar8;
  SOCKET SVar9;
  SOCKET SVar10;
  char *pcVar11;
  undefined1 auStack_108 [32];
  undefined8 *local_e8;
  SOCKET local_e0;
  uint local_d8;
  SOCKET local_d0;
  uint local_c8;
  SOCKET local_c0;
  undefined8 *local_b8;
  int local_a8 [2];
  longlong local_a0;
  sockaddr local_98 [2];
  sockaddr local_78 [2];
  undefined2 local_58;
  undefined8 local_56;
  undefined8 local_4e;
  undefined8 local_46;
  undefined2 local_3e;
  ulonglong local_38;
  
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_108;
  if (param_2 == (undefined8 *)0x0) {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar6 = FUN_180002910();
      local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,0x80);
      FUN_180002af0(uVar6,4,"[%s@%d] pInParam is null","CMQServerListenMgr::DoAccept");
    }
  }
  else {
    local_a0 = param_2[2];
    if (local_a0 == -1) {
      cVar2 = FUN_180002bf0(4);
      if (cVar2 != '\0') {
        uVar6 = FUN_180002910();
        local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,0x85);
        FUN_180002af0(uVar6,4,"[%s@%d] hSocketHandle is null","CMQServerListenMgr::DoAccept");
      }
    }
    else {
      iVar5 = *(int *)(param_2 + 1);
      lVar7 = local_a0;
      while (local_a0 = lVar7, iVar5 != 0) {
        SVar10 = 0;
        local_58 = 0;
        local_56 = 0;
        local_4e = 0;
        local_46 = 0;
        local_3e = 0;
        s = FUN_180038030(param_2[2],&local_58);
        if (s != 0xffffffffffffffff) {
          local_a8[0] = 0x1c;
          iVar5 = getpeername(s,local_98,local_a8);
          if (iVar5 == 0) {
            getsockname(s,local_78,local_a8);
          }
          lVar7 = FUN_18003ef84(0x108,&DAT_18005ec89);
          if ((lVar7 == 0) ||
             (puVar8 = (undefined8 *)FUN_18002b080(lVar7), puVar8 == (undefined8 *)0x0)) {
            cVar2 = FUN_180002bf0(4);
            if (cVar2 != '\0') {
              uVar6 = FUN_180002910();
              local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,0x9d);
              pcVar11 = "[%s@%d] pIocpTcp == NULL,socketFd:%d";
LAB_180037ce1:
              local_e0 = s;
              FUN_180002af0(uVar6,4,pcVar11,"CMQServerListenMgr::DoAccept");
            }
          }
          else {
            cVar2 = FUN_180002bf0(2);
            if (cVar2 != '\0') {
              uVar3 = ntohs(local_98[0].sa_data._0_2_);
              memset(&DAT_180874040,0,0x80);
              if (local_98[0].sa_family == 2) {
                SVar9 = FUN_180038c80(local_98[0].sa_data + 2,&DAT_180874040,0x80);
              }
              else {
                SVar9 = SVar10;
                if (local_98[0].sa_family == 0x17) {
                  SVar9 = FUN_180038d40(local_98[0].sa_data + 6);
                }
              }
              uVar4 = ntohs(local_78[0].sa_data._0_2_);
              memset(&DAT_180874040,0,0x80);
              if (local_78[0].sa_family == 2) {
                SVar10 = FUN_180038c80(local_78[0].sa_data + 2,&DAT_180874040,0x80);
              }
              else if (local_78[0].sa_family == 0x17) {
                SVar10 = FUN_180038d40(local_78[0].sa_data + 6);
              }
              uVar6 = FUN_180002910();
              local_c8 = (uint)uVar3;
              local_d8 = (uint)uVar4;
              local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,0xa2);
              local_e0 = SVar10;
              local_d0 = SVar9;
              local_c0 = s;
              local_b8 = puVar8;
              FUN_180002af0(uVar6,2,
                            "[%s@%d] ProcAcceptDevConnect, local addr<%s:%d>,client addr<%s:%d>,connect socketid[%d],pIocpTcp[%p]"
                            ,"CMQServerListenMgr::DoAccept");
            }
            iVar5 = FUN_18002b540(puVar8,s);
            if (iVar5 == 0) {
              puVar8[0x19] = param_2[3];
              puVar8[0x18] = *param_2;
              puVar8[0x1a] = param_2[4];
              puVar8[0x1b] = param_2[5];
              uVar1 = *(undefined4 *)(param_2 + 8);
              puVar8[5] = 0x18;
              *(undefined4 *)(puVar8 + 0x1d) = uVar1;
              puVar8[4] = 0;
              *(undefined1 *)((longlong)puVar8 + 0x32) = 1;
              *(undefined1 *)(puVar8 + 6) = 0;
              *puVar8 = 0;
              puVar8[1] = 0;
              puVar8[2] = 0;
              uVar6 = *param_2;
              puVar8[0x1e] = param_2[6];
              puVar8[0x1f] = uVar6;
              if ((code *)param_2[7] != (code *)0x0) {
                (*(code *)param_2[7])(*param_2,puVar8);
              }
              local_e8 = puVar8;
              iVar5 = FUN_18002bf60(puVar8,puVar8,*(undefined4 *)(puVar8 + 5),param_2[4]);
              if ((iVar5 != 0) && (cVar2 = FUN_180002bf0(4), cVar2 != '\0')) {
                uVar6 = FUN_180002910();
                local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,0xbf);
                pcVar11 = "[%s@%d] m_cIocpTcp RecvData Fail!  socketFd:%d";
                goto LAB_180037ce1;
              }
            }
            else {
              cVar2 = FUN_180002bf0(4);
              if (cVar2 != '\0') {
                uVar6 = FUN_180002910();
                local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,0xa6);
                local_e0 = s;
                FUN_180002af0(uVar6,4,"[%s@%d] Open Fail, m_cIocpTcp Open Fail, socketFd:%d",
                              "CMQServerListenMgr::DoAccept");
              }
              closesocket(s);
              FUN_180003520(puVar8);
            }
          }
        }
        lVar7 = local_a0;
        iVar5 = *(int *)(param_2 + 1);
      }
      if ((undefined8 *)param_2[9] != (undefined8 *)0x0) {
        ReleaseSemaphore(*(HANDLE *)param_2[9],1,(LPLONG)0x0);
      }
      cVar2 = FUN_180002bf0(2);
      if (cVar2 != '\0') {
        uVar6 = FUN_180002910();
        local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,199);
        local_e0 = lVar7;
        FUN_180002af0(uVar6,2,"[%s@%d] exit accpet ----hSocketHandle[%d]",
                      "CMQServerListenMgr::DoAccept");
      }
    }
  }
  return;
}

