// rea decompile_all
// name: FUN_18002b540
// address: 0x18002b540
// body: available
// range: 0x18002b540-0x18002ba6e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_18002b540(longlong param_1,longlong param_2,undefined8 param_3)

{
  HANDLE ExistingCompletionPort;
  void *pvVar1;
  char cVar2;
  int iVar3;
  DWORD DVar4;
  undefined8 uVar5;
  HANDLE pvVar6;
  LPVOID pvVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  undefined4 uVar11;
  u_long local_res8 [2];
  undefined8 local_res18;
  undefined4 uVar12;
  undefined8 in_stack_ffffffffffffffc0;
  
  lVar9 = DAT_18005f2b0;
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffffc0 >> 0x20);
  lVar10 = 0;
  *(longlong *)(param_1 + 0x40) = param_2;
  *(longlong *)(param_1 + 0x38) = lVar9;
  local_res18 = param_3;
  if ((lVar9 == 0) || (param_2 == -1)) {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,4,"[%s@%d] %s","CIocpTcpTransmitter::Open",199,
                    "CIocpTcpTransmitter Open fail, m_hAsyncIocpQueue == HPR_INVALID_ASYNCIOQUEUE || m_iConnSocketFd == HPR_INVALID_SOCKET"
                   );
    }
    iVar3 = -4;
    goto LAB_18002b980;
  }
  iVar3 = FUN_1800382f0(param_2);
  if (iVar3 != 0) {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      DVar4 = GetLastError();
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,4,
                    "[%s@%d] CIocpTcpTransmitter Open fail, HPR_SetBuffSize fail, errCode<%d>",
                    "CIocpTcpTransmitter::Open",0xce,CONCAT44(uVar12,DVar4));
    }
    goto LAB_18002b980;
  }
  local_res18 = CONCAT44(local_res18._4_4_,1);
  iVar3 = setsockopt(*(SOCKET *)(param_1 + 0x40),0xffff,4,(char *)&local_res18,4);
  if (iVar3 != 0) {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      DVar4 = GetLastError();
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,4,
                    "[%s@%d] CIocpTcpTransmitter Open fail, HPR_SetReuseAddr fail, errCode<%d>",
                    "CIocpTcpTransmitter::Open",0xd7,CONCAT44(uVar12,DVar4));
    }
    goto LAB_18002b980;
  }
  pvVar6 = *(HANDLE *)(param_1 + 0x40);
  ExistingCompletionPort = *(HANDLE *)(param_1 + 0x38);
  local_res8[0] = 1;
  iVar3 = ioctlsocket((longlong)(int)pvVar6,-0x7ffb9982,local_res8);
  uVar11 = 0;
  if ((iVar3 != 0) ||
     (pvVar6 = CreateIoCompletionPort
                         (pvVar6,ExistingCompletionPort,(ulonglong)pvVar6 & 0xffffffff,0),
     pvVar6 == (HANDLE)0x0)) {
    iVar3 = -1;
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      if (DAT_18005f2bc != '\0') {
        pvVar7 = TlsGetValue(DAT_18005c984);
        uVar11 = (int)pvVar7;
      }
      DVar4 = GetLastError();
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,4,
                    "[%s@%d] CIocpTcpTransmitter Open fail, HPR_AsyncIO_BindIOHandleToQueueEx fail, errCode<%d>,hpr err[%d],m_iConnSocketFd[%d],iRet[%d]"
                    ,"CIocpTcpTransmitter::Open",0xe5,CONCAT44(uVar12,DVar4),uVar11,
                    *(undefined8 *)(param_1 + 0x40),0xffffffff);
    }
    goto LAB_18002b980;
  }
  cVar2 = FUN_180002bf0(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_180002910();
    FUN_180002af0(uVar5,2,
                  "[%s@%d] CIocpTcpTransmitter HPR_AsyncIO_BindIOHandleToQueueEx succ socketid[%d]",
                  "CIocpTcpTransmitter::Open",0xea,*(undefined8 *)(param_1 + 0x40));
  }
  iVar3 = 0;
  if (*(longlong *)(param_1 + 0x48) == 0) {
    lVar8 = FUN_18003ef84(0x60,&DAT_18005ec89);
    lVar9 = lVar10;
    if (lVar8 != 0) {
      FUN_1800383d0(lVar8 + 0x30);
      lVar9 = lVar8;
    }
    *(longlong *)(param_1 + 0x48) = lVar9;
    if (lVar9 != 0) goto LAB_18002b7dd;
    cVar2 = FUN_180002bf0(4);
    if (cVar2 == '\0') goto LAB_18002b980;
    uVar5 = FUN_180002910();
    uVar12 = 0xf9;
  }
  else {
LAB_18002b7dd:
    cVar2 = FUN_180002bf0(2);
    if (cVar2 != '\0') {
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,2,"[%s@%d] create m_pSendIocpData:%p","CIocpTcpTransmitter::Open",0xfd,
                    *(undefined8 *)(param_1 + 0x48));
    }
    LOCK();
    *(undefined4 *)(*(longlong *)(param_1 + 0x48) + 0x28) = 1;
    UNLOCK();
    **(undefined4 **)(param_1 + 0x48) = 0;
    *(undefined8 *)(*(longlong *)(param_1 + 0x48) + 0x18) = 0;
    *(undefined8 *)(*(longlong *)(param_1 + 0x48) + 8) = 0;
    *(undefined4 *)(*(longlong *)(param_1 + 0x48) + 0x5c) = 0;
    if (*(longlong *)(param_1 + 0x78) != 0) {
LAB_18002b8af:
      cVar2 = FUN_180002bf0(2);
      if (cVar2 != '\0') {
        uVar5 = FUN_180002910();
        FUN_180002af0(uVar5,2,"[%s@%d] create m_pRevcIocpData:%p","CIocpTcpTransmitter::Open",0x10f,
                      *(undefined8 *)(param_1 + 0x78));
      }
      LOCK();
      *(undefined4 *)(*(longlong *)(param_1 + 0x78) + 0x28) = 1;
      UNLOCK();
      **(undefined4 **)(param_1 + 0x78) = 1;
      *(undefined8 *)(*(longlong *)(param_1 + 0x78) + 0x18) = 0;
      *(undefined8 *)(*(longlong *)(param_1 + 0x78) + 8) = 0;
      *(undefined4 *)(*(longlong *)(param_1 + 0x78) + 0x5c) = 0;
      *(undefined4 *)(param_1 + 0xac) = 1;
      return 0;
    }
    lVar9 = FUN_18003ef84(0x60,&DAT_18005ec89);
    if (lVar9 != 0) {
      FUN_1800383d0(lVar9 + 0x30);
      lVar10 = lVar9;
    }
    *(longlong *)(param_1 + 0x78) = lVar10;
    if (lVar10 != 0) goto LAB_18002b8af;
    cVar2 = FUN_180002bf0(4);
    if (cVar2 == '\0') goto LAB_18002b980;
    uVar5 = FUN_180002910();
    uVar12 = 0x10a;
  }
  FUN_180002af0(uVar5,4,"[%s@%d] %s","CIocpTcpTransmitter::Open",uVar12,
                "CIocpTcpTransmitter Open fail, new IOCP_DATA fail");
LAB_18002b980:
  *(undefined8 *)(param_1 + 0x40) = 0xffffffffffffffff;
  if (*(longlong *)(param_1 + 0x78) != 0) {
    cVar2 = FUN_180002bf0(2);
    if (cVar2 != '\0') {
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,2,"[%s@%d] delete m_pRevcIocpData:%p","CIocpTcpTransmitter::Open",0x122,
                    *(undefined8 *)(param_1 + 0x78));
    }
    pvVar1 = *(void **)(param_1 + 0x78);
    if (pvVar1 != (void *)0x0) {
      if ((LPCRITICAL_SECTION)((longlong)pvVar1 + 0x30) != (LPCRITICAL_SECTION)0x0) {
        DeleteCriticalSection((LPCRITICAL_SECTION)((longlong)pvVar1 + 0x30));
      }
      operator_delete(pvVar1);
    }
    *(undefined8 *)(param_1 + 0x78) = 0;
  }
  if (*(longlong *)(param_1 + 0x48) != 0) {
    cVar2 = FUN_180002bf0(2);
    if (cVar2 != '\0') {
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,2,"[%s@%d] delete m_pSendIocpData:%p","CIocpTcpTransmitter::Open",0x128,
                    *(undefined8 *)(param_1 + 0x48));
    }
    pvVar1 = *(void **)(param_1 + 0x48);
    if (pvVar1 != (void *)0x0) {
      if ((LPCRITICAL_SECTION)((longlong)pvVar1 + 0x30) != (LPCRITICAL_SECTION)0x0) {
        DeleteCriticalSection((LPCRITICAL_SECTION)((longlong)pvVar1 + 0x30));
      }
      operator_delete(pvVar1);
    }
    *(undefined8 *)(param_1 + 0x48) = 0;
  }
  return iVar3;
}

